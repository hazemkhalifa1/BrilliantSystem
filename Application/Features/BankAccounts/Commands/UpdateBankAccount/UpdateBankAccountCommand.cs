using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BankAccounts.Dtos;

namespace BrilliantSystem.Application.Features.BankAccounts.Commands.UpdateBankAccount
{
    public record UpdateBankAccountCommand : ICommand<BankAccountDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public Guid BankId { get; set; }
    }
}