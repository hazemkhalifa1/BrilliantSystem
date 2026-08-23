using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.BankAccounts.Commands.DeleteBankAccount
{
    public record DeleteBankAccountCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
    }
}