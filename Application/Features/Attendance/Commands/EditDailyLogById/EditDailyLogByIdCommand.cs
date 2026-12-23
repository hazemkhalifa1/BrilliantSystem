using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Attendance.Commands.EditDailyLogById
{
    public record EditDailyLogByIdCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public int EmployeeCode { get; set; }
        public DateOnly? Date { get; set; }
        public TimeSpan TotalLate { get; set; }
        public TimeSpan TotalOverTime { get; set; }
        public TimeOnly? TimeIn { get; set; } = null;
        public TimeOnly? TimeOut { get; set; } = null;
        public AttendanceDailyStatus Status { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
