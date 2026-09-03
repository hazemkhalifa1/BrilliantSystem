using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Cashs.Dto;

namespace BrilliantSystem.Application.Features.Cashs.Queries.GetAllCashs
{
    public record GetAllCashsQuery : IQuery<List<CashDto>>
    {
        public string? Search { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}
