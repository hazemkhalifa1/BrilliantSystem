using FluentValidation;

namespace BrilliantSystem.Application.Features.Employees.Commands.CreateEmployee
{
    public class CreateEmployeeCommandValidation : AbstractValidator<CreateEmployeeCommand>
    {
        public CreateEmployeeCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty();

            RuleFor(x => x.DepartmentId)
                .NotEmpty();

            RuleFor(x => x.HiringDocTypeId)
                .NotEmpty();

            RuleFor(x => x.Salary)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Age)
                .GreaterThan(0);
        }
    }
}
