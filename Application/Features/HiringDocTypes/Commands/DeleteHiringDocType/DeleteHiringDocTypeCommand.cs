using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Commands.DeleteHiringDocType
{
    public record DeleteHiringDocTypeCommand(Guid Id) : IQuery<bool>;
}
