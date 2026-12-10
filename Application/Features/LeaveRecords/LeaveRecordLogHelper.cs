using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Application.Features.LeaveRecords
{

    internal static class LeaveRecordLogHelper
    {
        public static AttendanceDailyStatus StatusFor(LeaveReason reason) =>
            reason == LeaveReason.RD
                ? AttendanceDailyStatus.ReplacementDayOff
                : AttendanceDailyStatus.Vacation;

        public static bool IsLeaveLog(DailyAttendanceLog log) =>
            log.Status is AttendanceDailyStatus.Vacation or AttendanceDailyStatus.ReplacementDayOff;

        public static async Task AddMissingLogsAsync(
            IUnitOfWork unitOfWork,
            Employee employee,
            DateOnly from,
            DateOnly to,
            LeaveReason reason,
            CancellationToken cancellationToken)
        {
            if (to < from)
                return;

            var existingDates = (await unitOfWork.Repository<DailyAttendanceLog>()
                .GetAsync(l => l.EmployeeId == employee.Id && l.Date >= from && l.Date <= to, cancellationToken))
                .Select(l => l.Date)
                .ToHashSet();

            for (var date = from; date <= to; date = date.AddDays(1))
            {
                if (existingDates.Contains(date))
                    continue;
                await unitOfWork.Repository<DailyAttendanceLog>().AddAsync(new DailyAttendanceLog
                {
                    EmployeeId = employee.Id,
                    EmployeeCode = employee.EmployeeCode,
                    Date = date,
                    TimeIn = null,
                    TimeOut = null,
                    TotalLate = TimeSpan.Zero,
                    Status = StatusFor(reason),
                    Notes = reason != LeaveReason.RD ? (employee.GetRemainingBalance() > 0 ? "In Limit" : "Out Limit") : $"Auto-generated leave log on {DateTime.Now:yyyy-MM-dd HH:mm:ss}"
                }, cancellationToken);
            }
        }
    }
}
