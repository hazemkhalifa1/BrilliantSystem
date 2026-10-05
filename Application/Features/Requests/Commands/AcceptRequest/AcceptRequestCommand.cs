using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Requests.Commands.AcceptRequest
{
    public record AcceptRequestCommand(Guid RequestId, Guid ApproverId, string? RoleName, string? Comment) : ICommand<bool>;
}