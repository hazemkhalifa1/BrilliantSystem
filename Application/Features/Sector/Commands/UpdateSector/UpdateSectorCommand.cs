using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Sectors.Commands.UpdateSector
{
    public record UpdateSectorCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid? ParentSectorId { get; set; }
    }
}
