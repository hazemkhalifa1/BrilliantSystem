using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Banks.Dtos;

namespace BrilliantSystem.Application.Features.Banks.Queries.GetAllBanks
{
    public record GetAllBanksQuery : IQuery<IReadOnlyList<BankDto>>
    {
        public string? Search { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}