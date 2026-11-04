using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ProductCategories.DTOs;

namespace BrilliantSystem.Application.Features.ProductCategories.Queries.GetProductCategoryById
{
    public record GetProductCategoryByIdQuery : IQuery<ProductCategoryDto>
    {
        public Guid Id { get; set; }
    }
}
