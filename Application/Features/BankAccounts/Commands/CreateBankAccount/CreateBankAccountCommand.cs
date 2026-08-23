using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BankAccounts.Dtos;

namespace BrilliantSystem.Application.Features.BankAccounts.Commands.CreateBankAccount
{
    public record CreateBankAccountCommand : ICommand<BankAccountDto>
    {
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public Guid BankId { get; set; }
    }
}