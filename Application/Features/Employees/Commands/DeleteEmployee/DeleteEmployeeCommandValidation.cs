using FluentValidation;

namespace BrilliantSystem.Application.Features.Employees.Commands.DeleteEmployee
{
    public class DeleteEmployeeCommandValidation : AbstractValidator<DeleteEmployeeCommand>
    {
        public DeleteEmployeeCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
