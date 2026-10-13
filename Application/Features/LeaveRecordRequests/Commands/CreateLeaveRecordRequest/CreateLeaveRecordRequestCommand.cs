using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.LeaveRecordRequests.Commands.CreateLeaveRecordRequest
{
    public record CreateLeaveRecordRequestCommand : ICommand<bool>
    {
        public Guid EmployeeId { get; set; }
        public DateOnly LeaveDate { get; set; }
        public DateOnly ToDate { get; set; }
        public LeaveReason Reason { get; set; }
        public int Days { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
