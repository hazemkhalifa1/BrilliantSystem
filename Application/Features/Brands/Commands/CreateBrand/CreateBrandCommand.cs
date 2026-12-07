using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Brands.Commands.CreateBrand
{
    public record CreateBrandCommand : ICommand<bool>
    {
        public string Name { get; set; } = string.Empty;
        public Guid SectorId { get; set; } = Guid.Empty;
    }
}
