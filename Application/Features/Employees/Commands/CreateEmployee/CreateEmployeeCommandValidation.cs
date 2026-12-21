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

            RuleFor(x => x.Birthday)
                .LessThan(DateTime.Today).WithMessage("Birthday must be in the past");

            RuleFor(x => x.HiringDate)
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Hiring Date must be in the past");

            RuleFor(x => x.EmployeeType)
                .NotEmpty().WithMessage("Employee Type is required");
        }
    }
}
