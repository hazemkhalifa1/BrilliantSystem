using FluentValidation;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.CreateEmployeeHiringDoc
{
    public class CreateEmployeeHiringDocCommandValidation : AbstractValidator<CreateEmployeeHiringDocCommand>
    {
        public CreateEmployeeHiringDocCommandValidation()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty();

            RuleFor(x => x.HiringDocId)
                .NotEmpty();

            RuleFor(x => x.File)
                .NotNull().WithMessage("File is required.");
        }
    }
}
