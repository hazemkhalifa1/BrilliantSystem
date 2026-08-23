using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.BOMLists.Commands.DeleteBOMList
{
    public record DeleteBOMListCommand(Guid Id) : IQuery<bool>;
}
