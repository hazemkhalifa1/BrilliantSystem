using FluentValidation;

namespace BrilliantSystem.Application.Features.Employees.Commands.CreateEmployee
{
    public class CreateEmployeeCommandValidation : AbstractValidator<CreateEmployeeCommand>
    {
        public CreateEmployeeCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");

            RuleFor(x => x.DepartmentId)
                .NotEmpty().WithMessage("Department is required");

            RuleFor(x => x.HiringDocTypeId)
                .NotEmpty().WithMessage("Hiring Doc Type is required");

            RuleFor(x => x.ShiftId)
                .NotEmpty().WithMessage("Shift Type is required");

            RuleFor(x => x.EmployeeCode)
                .NotEmpty().WithMessage("Employee Code is required");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required");

            RuleFor(x => x.Salary)
                .GreaterThan(0).WithMessage("Salary must be greater than 0");

            RuleFor(x => x.Age)
                .GreaterThan(18).WithMessage("Age must be greater than 18");
        }
    }
}
