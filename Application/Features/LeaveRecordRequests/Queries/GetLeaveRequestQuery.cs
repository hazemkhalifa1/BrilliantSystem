using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.LeaveRecordRequests.Dtos;

namespace BrilliantSystem.Application.Features.LeaveRecordRequests.Queries
{
    public class GetLeaveRequestQuery : IQuery<LeaveRecordRequestDto>
    {
        public Guid RequestId { get; set; }
        public Guid UserId { get; set; }
    }
}
