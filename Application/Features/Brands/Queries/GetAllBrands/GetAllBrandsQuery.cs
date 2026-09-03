using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Brands.DTOs;

namespace BrilliantSystem.Application.Features.Brands.Queries.GetAllBrands
{
    public record GetAllBrandsQuery : IQuery<PagedResult<BrandDto>>
    {
        public string? Search { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}
