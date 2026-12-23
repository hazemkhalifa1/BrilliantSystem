using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Infrastructure.Services
{
    /// <summary>
    /// Periodically pulls raw attendance logs from the ZKTeco device and folds
    /// them into per-employee / per-day records (TimeIn, TimeOut, Status) stored
    /// in the database. Queries then read from the DB instead of hitting the
    /// device on every request.
    /// </summary>
    public class AttendanceSyncService : IHostedService, IDisposable
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AttendanceSyncService> _logger;
        private Timer? _timer;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);
        private readonly TimeSpan _startupDelay = TimeSpan.FromSeconds(10);

        private const string DeviceIp = "192.168.1.201";
        private const int DevicePort = 4370;
        private const int DevicePassword = 2001;

        public AttendanceSyncService(
            IServiceScopeFactory scopeFactory,
            ILogger<AttendanceSyncService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Attendance sync service starting. First pull in {Delay}s.", _startupDelay.TotalSeconds);
            _timer = new Timer(SyncNow, null, _startupDelay, _interval);
            return Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Attendance sync service stopping.");
            _timer?.Change(Timeout.Infinite, 0);
            await Task.CompletedTask;
        }

        private void SyncNow(object? state)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    await PullAndPersistAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Attendance sync failed.");
                }
            });
        }

        public async Task<int> PullAndPersistAsync(CancellationToken cancellationToken = default)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            await using var _unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var zk = scope.ServiceProvider.GetRequiredService<IZKTecoService>();

            _logger.LogInformation("Pulling attendance logs from device {Ip}:{Port}...", DeviceIp, DevicePort);

            // get logs
            var logs = await zk.GetAttendanceLogsAsync(DeviceIp, DevicePort, DevicePassword, cancellationToken);
            _logger.LogInformation("Pulled {Count} raw log(s).", logs.Count);

            if (logs.Count == 0)
                _logger.LogInformation("No raw attendance logs were pulled; only remote shift days will be processed.");

            // get Shifts
            var Shifts = await _unitOfWork.Repository<Shift>().Query().Include(s => s.ShiftPolicyies).Include(s => s.ExceptionDays).ToListAsync(cancellationToken);

            //get Employees
            var Employees = await _unitOfWork.Repository<Employee>()
                .Query(e => e.EmployeeCode != 0)
                .Include(e => e.ExitPermits)
                .ToListAsync(cancellationToken);
            // Group by (EmployeeCode, Date-only).

            var HalfDayleavre = await _unitOfWork.Repository<LeaveRecord>().Query(l => l.Days == 0.5m).ToListAsync(cancellationToken);

            var grouped = logs
                .Where(l => l.EmployeeCode != null)
                .GroupBy(l => new { EmployeeCode = int.Parse(l.EmployeeCode), Date = l.DateTime.Date })
                .ToList();

            var today = DateOnly.FromDateTime(DateTime.Now);

            var minDate = grouped.Count > 0
                ? DateOnly.FromDateTime(grouped.Min(g => g.Key.Date))
                : today;

            var maxDate = grouped.Count > 0
                ? DateOnly.FromDateTime(grouped.Max(g => g.Key.Date))
                : today;

            // Remote days still need a log even when nobody has badged yet,
            // so make sure today is always part of the processed range.
            if (maxDate < today)
                maxDate = today;

            var existing = await _unitOfWork.Repository<DailyAttendanceLog>()
                .Query(x => x.Date >= minDate && x.Date <= maxDate)
                .ToListAsync(cancellationToken);

            var existingMap = existing
                .ToDictionary(e => (e.EmployeeCode, e.Date));

            // تتبع الصفوف اللي هتتعمل في الـ sync الحالي عشان نمنع التكرار
            var createdKeys = existingMap.Keys.ToHashSet();

            foreach (var grp in grouped)
            {
                var times = grp.Select(l => l.DateTime).OrderBy(t => t).ToList();

                DateTime timeIn = times.First();
                DateTime? timeOut = times.Count > 1 ? times.Last() : null;

                var date = DateOnly.FromDateTime(grp.Key.Date.Date);

                // ===== 1) هات الموظف والشيفت =====
                var employee = Employees.FirstOrDefault(kv => kv.EmployeeCode == grp.Key.EmployeeCode);
                var shift = Shifts?.FirstOrDefault(s => s.Id == employee?.ShiftId);

                if (shift is null)
                {
                    _logger.LogError("Employee With code {employeecode} doesn't have Shift", employee?.EmployeeCode);
                    shift = Shifts?.First();
                }

                // اليوم لو نوعه Remote في شيفت الموظف يبقى الحالة Remote مهما كانت البصمة.
                var isRemoteShiftDay = shift is not null &&
                    shift.ExceptionDays.Any(ed => ed.Day == date.DayOfWeek && ed.DayType == ShiftDayType.Remote);

                // ===== 2) احسب Late =====
                TimeSpan lateTime = TimeSpan.Zero;
                var timeInTimeOnly = TimeOnly.FromDateTime(timeIn.AddSeconds(-timeIn.Second));
                var exitPermit = employee?.ExitPermits.FirstOrDefault(e => e.ExitPermitDate == date);

                if (exitPermit is not null)
                {
                    if (exitPermit.Type == ExitPermitType.In)
                        timeInTimeOnly = timeInTimeOnly.AddHours(-exitPermit.Houers);
                    else if (exitPermit.Type == ExitPermitType.Out && timeOut.HasValue)
                        timeOut = timeOut.Value.AddHours(-exitPermit.Houers);
                }

                var halfDayLeave = HalfDayleavre.FirstOrDefault(l => l.EmployeeId == employee?.Id && l.LeaveDate <= date && l.ToDate >= date);
                TimeSpan haveDay = (shift.End - shift.Start) / 2;

                if (halfDayLeave is not null)
                {
                    if (halfDayLeave.Notes?.ToLower().Contains("in") == true)
                        timeInTimeOnly = timeInTimeOnly.AddHours(-haveDay.TotalHours);
                    else if (halfDayLeave.Notes?.ToLower().Contains("out") == true && timeOut.HasValue)
                        timeOut = timeOut.Value.AddHours(-haveDay.TotalHours);
                }

                if (timeInTimeOnly > shift.Start.AddMinutes(shift.LateGracePeriod))
                {
                    foreach (var policy in shift.ShiftPolicyies)
                    {
                        if (timeInTimeOnly > policy.StartedFrom.AddMinutes(policy.PeriodInMinutes))
                            continue;
                        else if (timeInTimeOnly > policy.StartedFrom)
                            lateTime += TimeSpan.FromMinutes(policy.ValueInMinutes);
                    }
                }

                // ===== 3) احسب Status =====
                AttendanceDailyStatus status;
                if (!timeOut.HasValue)
                {
                    status = AttendanceDailyStatus.CheckedIn;
                }
                else
                {
                    var shiftEndTime = shift.ExceptionDays
                        .Where(e => timeOut.Value.DayOfWeek == e.Day)
                        .Select(e => (TimeOnly?)e.End)
                        .FirstOrDefault();

                    var endTime = shiftEndTime ?? shift.End;

                    status = TimeOnly.FromDateTime(timeOut.Value) < endTime.AddMinutes(-shift.EarlyGracePeriod)
                        ? lateTime > TimeSpan.Zero ?
                            AttendanceDailyStatus.LateAndEarlyLeave :
                            AttendanceDailyStatus.EarlyLeave
                        : lateTime > TimeSpan.Zero ?
                        AttendanceDailyStatus.LateArrival :
                        AttendanceDailyStatus.OnTime;
                }

                if (isRemoteShiftDay)
                {
                    status = AttendanceDailyStatus.Remote;
                    lateTime = TimeSpan.Zero;
                }

                // ===== 4) Update أو Insert =====
                if (existingMap.TryGetValue((grp.Key.EmployeeCode, date), out var row))
                {
                    row.TimeIn = TimeOnly.FromDateTime(timeIn);
                    row.TimeOut = timeOut.HasValue ? TimeOnly.FromDateTime(timeOut.Value) : null;
                    row.Status = status;
                    row.TotalLate = lateTime > TimeSpan.Zero ? lateTime : TimeSpan.Zero;
                }
                else if (createdKeys.Add((grp.Key.EmployeeCode, date)))
                {
                    await _unitOfWork.Repository<DailyAttendanceLog>().AddAsync(new DailyAttendanceLog
                    {
                        EmployeeCode = grp.Key.EmployeeCode,
                        EmployeeId = employee?.Id == Guid.Empty ? null : employee?.Id,
                        Date = date,
                        TimeIn = TimeOnly.FromDateTime(timeIn),
                        TimeOut = timeOut.HasValue ? TimeOnly.FromDateTime(timeOut.Value) : null,
                        TotalLate = lateTime > TimeSpan.Zero ? lateTime : TimeSpan.Zero,
                        //TotalOvertime = shift.End < TimeOnly.FromDateTime(timeOut.) ? (TimeOnly.FromDateTime(timeOut ?? timeIn) - shift.End) : TimeSpan.Zero,
                        TotalOvertime = timeOut.HasValue && TimeOnly.FromDateTime(timeOut.Value) > shift.End.AddHours(1)
                            ? TimeOnly.FromDateTime(timeOut.Value.AddSeconds(-timeOut.Value.Second)) - shift.End
                            : TimeSpan.Zero,
                        Status = status,
                        CreatedAt = DateTime.Now,
                        Notes = $"Auto-generated from ZKTeco logs on {DateTime.Now:yyyy-MM-dd HH:mm:ss}"
                    }, cancellationToken);
                }
            }

            // ===== 5) أيام الـ Remote: موظفين العقد Remote + أي يوم في الشيفت
            //              نوعه Remote بيتعملهم Log إنهم Remote.
            // (لو عندهم بصمة فعلية في اليوم ده بنسيبها زي ما هي)
            var shiftById = Shifts.ToDictionary(s => s.Id);
            var remoteEmployees = Employees
                .Where(e => e.ContractType == ContractType.Remote ||
                            (shiftById.TryGetValue(e.ShiftId, out var s) &&
                             s.ExceptionDays.Any(ed => ed.DayType == ShiftDayType.Remote)))
                .ToList();

            foreach (var remote in remoteEmployees)
            {
                if (remote.EmployeeCode == 0)
                    continue;

                shiftById.TryGetValue(remote.ShiftId, out var shift);
                var isAlwaysRemote = remote.ContractType == ContractType.Remote;

                for (var date = minDate; date <= maxDate; date = date.AddDays(1))
                {
                    var isRemoteShiftDay = shift is not null &&
                        shift.ExceptionDays.Any(ed =>
                            ed.Day == date.DayOfWeek && ed.DayType == ShiftDayType.Remote);

                    if (!isAlwaysRemote && !isRemoteShiftDay)
                        continue;

                    if (!createdKeys.Add((remote.EmployeeCode, date)))
                        continue; // عنده صف بالفعل (بصمة أو Remote log سابق)

                    await _unitOfWork.Repository<DailyAttendanceLog>().AddAsync(new DailyAttendanceLog
                    {
                        EmployeeCode = remote.EmployeeCode,
                        EmployeeId = remote.Id == Guid.Empty ? null : remote.Id,
                        Date = date,
                        TimeIn = null,
                        TimeOut = null,
                        TotalLate = TimeSpan.Zero,
                        Status = AttendanceDailyStatus.Remote,
                        CreatedAt = DateTime.Now,
                        Notes = isAlwaysRemote
                            ? $"Auto-generated remote log on {DateTime.Now:yyyy-MM-dd HH:mm:ss}"
                            : $"Auto-generated remote shift day ({date.DayOfWeek}) on {DateTime.Now:yyyy-MM-dd HH:mm:ss}"
                    }, cancellationToken);
                }
            }

            var saved = await _unitOfWork.CompleteAsync(cancellationToken);
            _logger.LogInformation("Attendance sync complete. {Saved} row(s) updated/added, {Records} employee-days.", saved, grouped.Count);
            return saved;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
