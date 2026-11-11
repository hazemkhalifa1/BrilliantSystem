using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.CreateProductCategory
{
    public record CreateProductCategoryCommand : ICommand<bool>
    {
        public string Name { get; set; } = string.Empty;
        public Guid BrandId { get; set; }

        /// <summary>Null creates a root category; otherwise a sub of an existing category of the same brand.</summary>
        public Guid? ParentCategoryId { get; set; }
    }
}
