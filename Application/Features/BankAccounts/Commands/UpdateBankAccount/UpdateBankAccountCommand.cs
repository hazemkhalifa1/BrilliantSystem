using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.BankAccounts.Commands.UpdateBankAccount
{
    public record UpdateBankAccountCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public Guid BankId { get; set; }
    }
}