using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;

namespace BrilliantSystem.Application.Features.LeaveRecords.Queries.GetLeaveRecordById
{
    public record GetLeaveRecordByIdQuery(Guid Id) : IQuery<LeaveRecordDto>;
}
