using FluentValidation;

namespace BrilliantSystem.Application.Features.Banks.Commands.CreateBank
{
    public class CreateBankCommandValidator : AbstractValidator<CreateBankCommand>
    {
        public CreateBankCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Bank name is required.")
                .MaximumLength(100).WithMessage("Bank name cannot exceed 100 characters.");
        }
    }
}