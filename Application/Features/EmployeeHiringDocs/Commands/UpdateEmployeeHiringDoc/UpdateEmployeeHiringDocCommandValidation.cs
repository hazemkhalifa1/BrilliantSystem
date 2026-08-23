using FluentValidation;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.UpdateEmployeeHiringDoc
{
    public class UpdateEmployeeHiringDocCommandValidation : AbstractValidator<UpdateEmployeeHiringDocCommand>
    {
        public UpdateEmployeeHiringDocCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.EmployeeId).NotEmpty();
            RuleFor(x => x.HiringDocId).NotEmpty();
            RuleFor(x => x.File).NotNull().WithMessage("File is required.");
        }
    }
}
