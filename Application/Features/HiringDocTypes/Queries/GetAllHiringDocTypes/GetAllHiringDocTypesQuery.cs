using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocTypes.Dtos;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Queries.GetAllHiringDocTypes
{
    public record GetAllHiringDocTypesQuery : IQuery<PagedResult<HiringDocTypeDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
