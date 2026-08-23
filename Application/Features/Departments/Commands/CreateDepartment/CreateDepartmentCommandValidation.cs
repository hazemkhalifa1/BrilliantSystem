using FluentValidation;

namespace BrilliantSystem.Application.Features.Departments.Commands.CreateDepartment
{
    public class CreateDepartmentCommandValidation : AbstractValidator<CreateDepartmentCommand>
    {
        public CreateDepartmentCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.");
        }
    }
}
