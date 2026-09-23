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

            var logs = await zk.GetAttendanceLogsAsync(DeviceIp, DevicePort, DevicePassword, cancellationToken);
            _logger.LogInformation("Pulled {Count} raw log(s).", logs.Count);

            if (logs.Count == 0)
                return 0;

            var Shifts = await _unitOfWork.Repository<Shift>().Query().Include(s => s.ShiftPolicyies).ToListAsync(cancellationToken);

            var EmployeeMap = await _unitOfWork.Repository<Employee>()
                .Query(e => e.EmployeeCode != null)
                .ToDictionaryAsync(e => e.Id, e => new { employeecode = e.EmployeeCode!, shiftId = e.ShiftId }, cancellationToken);
            // Group by (EmployeeCode, Date-only).
            var grouped = logs
                .Where(l => l.EmployeeCode != null)
                .GroupBy(l => new { l.EmployeeCode, l.DateTime.Date })
                .ToList();

            var minDate = DateOnly.FromDateTime(grouped.Min(g => g.Key.Date));
            var maxDate = DateOnly.FromDateTime(grouped.Max(g => g.Key.Date));

            var existing = await _unitOfWork.Repository<DailyAttendanceLog>()
                .Query(x => x.Date >= minDate && x.Date <= maxDate)
                .ToListAsync(cancellationToken);
            var existingMap = existing
                .ToDictionary(e => (e.EmployeeCode, e.Date));

            foreach (var grp in grouped)
            {
                var times = grp
                    .Select(l => l.DateTime)
                    .OrderBy(t => t)
                    .ToList();

                DateTime? timeIn = times.First();
                DateTime? timeOut = times.Count > 1 ? times.Last() : null;

                AttendanceDailyStatus status = timeOut.HasValue
                    ? AttendanceDailyStatus.Present
                    : AttendanceDailyStatus.MissingPunch;

                var date = DateOnly.FromDateTime(grp.Key.Date.Date);

                if (existingMap.TryGetValue((grp.Key.EmployeeCode, date), out var row))
                {
                    row.TimeIn = timeIn;
                    row.TimeOut = timeOut;
                    row.Status = status;
                }
                else
                {
                    var employee = EmployeeMap.FirstOrDefault(kv => kv.Value.employeecode == grp.Key.EmployeeCode);
                    var shift = Shifts?.FirstOrDefault(s => s.Id == employee.Value?.shiftId);

                    if (shift is null)
                    {
                        _logger.LogError("Employee With code {employeecode} doesn't have Shift", employee.Value?.employeecode);
                        shift = Shifts.First();
                    }

                    TimeSpan lateTime = TimeSpan.Zero;
                    var timeInTimeOnly = TimeOnly.FromDateTime(timeIn.Value);
                    var ti = timeInTimeOnly.Add(TimeSpan.FromSeconds(-timeInTimeOnly.Second));
                    if (ti > shift.Start.AddMinutes(shift.LateGracePeriod))
                    {
                        foreach (var policy in shift.ShiftPolicyies)
                        {
                            if (timeInTimeOnly > policy.StartedFrom.AddMinutes(policy.PeriodInMinutes))
                            {
                                continue;
                            }
                            else if (timeInTimeOnly > policy.StartedFrom)
                            {
                                lateTime += TimeSpan.FromMinutes(policy.ValueInMinutes);
                            }
                        }
                    }
                    await _unitOfWork.Repository<DailyAttendanceLog>().AddAsync(new DailyAttendanceLog
                    {
                        EmployeeCode = grp.Key.EmployeeCode,
                        EmployeeId = employee.Key == Guid.Empty ? null : employee.Key,
                        Date = date,
                        TimeIn = timeIn,
                        TimeOut = timeOut,
                        TotalLate = lateTime > TimeSpan.Zero ? lateTime : TimeSpan.Zero,
                        Status = status,
                        CreatedAt = DateTime.Now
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
