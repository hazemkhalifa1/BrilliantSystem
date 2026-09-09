using FluentValidation;

namespace BrilliantSystem.Application.Features.Shifts.Commands.CreateShift
{
    public class CreateShiftCommandValidation : AbstractValidator<CreateShiftCommand>
    {
        public CreateShiftCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.");

            RuleFor(x => x.Start)
                .NotEmpty().WithMessage("Start is required.");

            RuleFor(x => x.End)
                .NotEmpty().WithMessage("End is required.");
        }
    }
}
