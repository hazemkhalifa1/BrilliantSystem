using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Requests.Commands.RejectRequest
{
    public record RejectRequestCommand(Guid RequestId, Guid ApproverId, string? RoleName) : ICommand<bool>;
}