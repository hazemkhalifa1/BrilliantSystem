using FluentValidation;

namespace BrilliantSystem.Application.Features.BankAccounts.Commands.CreateBankAccount
{
    public class CreateBankAccountCommandValidator : AbstractValidator<CreateBankAccountCommand>
    {
        public CreateBankAccountCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Bank account name is required.")
                .MaximumLength(100).WithMessage("Bank account name cannot exceed 100 characters.");
            RuleFor(x => x.Balance)
                .GreaterThanOrEqualTo(0).WithMessage("Balance cannot be negative.");
            RuleFor(x => x.BankId)
                .NotEmpty().WithMessage("Bank is required.");
        }
    }
}