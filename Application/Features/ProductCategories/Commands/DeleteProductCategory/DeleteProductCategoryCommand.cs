using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.DeleteProductCategory
{
    public record DeleteProductCategoryCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
    }
}
