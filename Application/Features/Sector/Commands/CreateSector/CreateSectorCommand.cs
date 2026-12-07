using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Sectors.Commands.CreateSector
{
    public record CreateSectorCommand : ICommand<bool>
    {
        public string Name { get; set; } = string.Empty;
        public Guid? ParentSectorId { get; set; }
    }
}
