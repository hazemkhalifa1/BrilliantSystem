using FluentValidation;

namespace BrilliantSystem.Application.Features.ExitPermits.Commands.CreateExitPermit
{
    public class CreateExitPermitCommandValidation : AbstractValidator<CreateExitPermitCommand>
    {
        public CreateExitPermitCommandValidation()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty().WithMessage("Employee Id is required");

            RuleFor(x => x.Houers)
                .GreaterThan(0).WithMessage("Houers must be greater than 0 ");

            RuleFor(x => x.ExitPermitDate)
                .NotEmpty().WithMessage("Exit Permit Date is required");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Type is required");
        }
    }
}
