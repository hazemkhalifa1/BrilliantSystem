using FluentValidation;

namespace BrilliantSystem.Application.Features.BankAccounts.Commands.DeleteBankAccount
{
    public class DeleteBankAccountCommandValidation : AbstractValidator<DeleteBankAccountCommand>
    {
        public DeleteBankAccountCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Bank account Id is required.");
        }
    }
}