using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.UpdateProductCategory
{
    public record UpdateProductCategoryCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid BrandId { get; set; }

        /// <summary>Null makes the category a root; otherwise it is re-parented under a category of the same brand.</summary>
        public Guid? ParentCategoryId { get; set; }
    }
}
