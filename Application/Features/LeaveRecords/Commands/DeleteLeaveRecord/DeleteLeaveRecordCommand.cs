using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.DeleteLeaveRecord
{
    public record DeleteLeaveRecordCommand(Guid Id) : IQuery<bool>;
}
