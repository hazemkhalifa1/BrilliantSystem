using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.BankAccounts.Commands.CreateBankAccount
{
    public record CreateBankAccountCommand : ICommand<bool>
    {
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public Guid BankId { get; set; }
    }
}