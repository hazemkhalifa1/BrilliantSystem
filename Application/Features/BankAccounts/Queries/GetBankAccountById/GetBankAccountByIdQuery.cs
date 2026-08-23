using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BankAccounts.Dtos;

namespace BrilliantSystem.Application.Features.BankAccounts.Queries.GetBankAccountById
{
    public record GetBankAccountByIdQuery : IQuery<BankAccountDto>
    {
        public Guid Id { get; set; }
    }
}