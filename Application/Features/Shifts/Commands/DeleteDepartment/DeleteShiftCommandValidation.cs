using FluentValidation;

namespace BrilliantSystem.Application.Features.Shifts.Commands.DeleteShift
{
    public class DeleteShiftCommandValidation : AbstractValidator<DeleteShiftCommand>
    {
        public DeleteShiftCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
