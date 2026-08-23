using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BankAccounts.Dtos;

namespace BrilliantSystem.Application.Features.BankAccounts.Queries.GetAllBankAccounts
{
    public record GetAllBankAccountsQuery : IQuery<IReadOnlyList<BankAccountDto>>
    {
        public Guid? BankId { get; set; }

        public string? Search { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}