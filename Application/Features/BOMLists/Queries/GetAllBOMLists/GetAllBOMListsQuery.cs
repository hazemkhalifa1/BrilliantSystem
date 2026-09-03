using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BOMLists.Dtos;

namespace BrilliantSystem.Application.Features.BOMLists.Queries.GetAllBOMLists
{
    public record GetAllBOMListsQuery : IQuery<PagedResult<BOMListDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
