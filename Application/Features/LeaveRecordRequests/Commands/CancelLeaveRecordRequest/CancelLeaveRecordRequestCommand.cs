using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.LeaveRecordRequests.Commands.CancelLeaveRecordRequest
{
    public record CancelLeaveRecordRequestCommand : ICommand<bool>
    {
        public Guid EmployeeId { get; set; }
        public Guid RequestId { get; set; }
    }
}
