using FluentValidation;

namespace BrilliantSystem.Application.Features.Accounts.Commands.CreateAccount
{
    public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
    {
        public CreateAccountCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Account name is required.")
                .MaximumLength(250).WithMessage("Account name cannot exceed 250 characters.");

            RuleFor(x => x.ParentCode)
                .GreaterThan(0).WithMessage("Parent code must be greater than zero.");

            RuleFor(x => x.Level)
                .GreaterThanOrEqualTo(0).WithMessage("Level must not be negative.");
        }
    }
}