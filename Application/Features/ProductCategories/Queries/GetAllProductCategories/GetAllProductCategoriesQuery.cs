using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ProductCategories.DTOs;

namespace BrilliantSystem.Application.Features.ProductCategories.Queries.GetAllProductCategories
{
    public record GetAllProductCategoriesQuery : IQuery<PagedResult<ProductCategoryDto>>
    {
        public Guid? BrandId { get; set; }

        public Guid? SectorId { get; set; }

        public string? Search { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}
