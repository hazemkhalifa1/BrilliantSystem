using FluentValidation;

namespace BrilliantSystem.Application.Features.BankAccounts.Commands.UpdateBankAccount
{
    public class UpdateBankAccountCommandValidation : AbstractValidator<UpdateBankAccountCommand>
    {
        public UpdateBankAccountCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Bank account name is required.")
                .MaximumLength(100).WithMessage("Bank account name must not exceed 100 characters.");
            RuleFor(x => x.Balance)
                .GreaterThanOrEqualTo(0).WithMessage("Balance cannot be negative.");
            RuleFor(x => x.BankId)
                .NotEmpty().WithMessage("Bank is required.");
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Bank account ID is required.");
        }
    }
}