using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Brands.Commands.UpdateBrand
{
    public record UpdateBrandCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid SectorId { get; set; }
    }
}
