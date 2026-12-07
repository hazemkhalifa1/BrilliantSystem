using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Sectors.Commands.DeleteSector
{
    public record DeleteSectorCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
    }
}
