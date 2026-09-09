using FluentValidation;

namespace BrilliantSystem.Application.Features.Shifts.Commands.UpdateShift
{
    public class UpdateShiftCommandValidation : AbstractValidator<UpdateShiftCommand>
    {
        public UpdateShiftCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.Start).NotEmpty().WithMessage("Start time is required.");
            RuleFor(x => x.End).NotEmpty().WithMessage("End time is required.");
        }
    }
}
