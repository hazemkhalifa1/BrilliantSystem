using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.HiringDocs.Commands.DeleteHiringDoc
{
    public record DeleteHiringDocCommand(Guid Id) : IQuery<bool>;
}
