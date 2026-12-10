using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.CreateProductCategory
{
    public record CreateProductCategoryCommand : ICommand<bool>
    {
        public string Name { get; set; } = string.Empty;
        public Guid BrandId { get; set; }
        public List<Guid> SectorIds { get; set; } = new();
        public Guid? ParentCategoryId { get; set; }
    }
}
