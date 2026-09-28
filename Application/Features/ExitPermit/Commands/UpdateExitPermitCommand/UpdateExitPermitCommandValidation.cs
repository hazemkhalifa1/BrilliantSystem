using FluentValidation;

namespace BrilliantSystem.Application.Features.ExitPermits.Commands.UpdateExitPermit
{
    public class UpdateExitPermitCommandValidation : AbstractValidator<UpdateExitPermitCommand>
    {
        public UpdateExitPermitCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.EmployeeId).NotEmpty();
            RuleFor(x => x.Houers).GreaterThan(0);
            RuleFor(x => x.ExitPermitDate).NotEmpty();
            RuleFor(x => x.Type).IsInEnum().WithMessage("Type is required");
        }
    }
}
