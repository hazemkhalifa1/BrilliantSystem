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
            RuleFor(x => x.File)
                .NotNull().When(x => !x.NoNeed)
                .WithMessage("File is required unless the document is marked as not needed.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        }
    }
}
