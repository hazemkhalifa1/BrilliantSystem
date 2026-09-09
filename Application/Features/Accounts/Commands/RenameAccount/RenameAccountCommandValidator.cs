using FluentValidation;

namespace BrilliantSystem.Application.Features.Accounts.Commands.RenameAccount
{
    public class RenameAccountCommandValidator : AbstractValidator<RenameAccountCommand>
    {
        public RenameAccountCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Account id is required.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Account name is required.")
                .MaximumLength(250).WithMessage("Account name cannot exceed 250 characters.");
        }
    }
}