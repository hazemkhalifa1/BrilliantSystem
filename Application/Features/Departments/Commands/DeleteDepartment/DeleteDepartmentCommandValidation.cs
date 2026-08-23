using FluentValidation;

namespace BrilliantSystem.Application.Features.Departments.Commands.DeleteDepartment
{
    public class DeleteDepartmentCommandValidation : AbstractValidator<DeleteDepartmentCommand>
    {
        public DeleteDepartmentCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
