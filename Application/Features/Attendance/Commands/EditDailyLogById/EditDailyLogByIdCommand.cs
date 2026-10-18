using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Attendance.Commands.EditDailyLogById
{
    public record EditDailyLogByIdCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public Guid? EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public DateOnly? Date { get; set; }
        public AttendanceDailyStatus Status { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
