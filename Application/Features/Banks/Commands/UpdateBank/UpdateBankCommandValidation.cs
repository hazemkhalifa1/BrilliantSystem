using FluentValidation;

namespace BrilliantSystem.Application.Features.Banks.Commands.UpdateBank
{
    public class UpdateBankCommandValidation : AbstractValidator<UpdateBankCommand>
    {
        public UpdateBankCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Bank name is required.")
                .MaximumLength(100).WithMessage("Bank name must not exceed 100 characters.");
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Bank ID is required.");
        }
    }
}