using FluentValidation;

namespace BrilliantSystem.Application.Features.Departments.Commands.UpdateDepartment
{
    public class UpdateDepartmentCommandValidation : AbstractValidator<UpdateDepartmentCommand>
    {
        public UpdateDepartmentCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
        }
    }
}
