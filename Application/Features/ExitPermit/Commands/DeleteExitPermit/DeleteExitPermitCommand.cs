using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ExitPermits.Commands.DeleteExitPermit
{
    public record DeleteExitPermitCommand(Guid Id) : IQuery<bool>;
}
