using FluentValidation;

namespace BrilliantSystem.Application.Features.Employees.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommandValidation : AbstractValidator<UpdateEmployeeCommand>
    {
        public UpdateEmployeeCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.DepartmentId).NotEmpty().WithMessage("Department is required");
            RuleFor(x => x.ShiftId).NotEmpty().WithMessage("Shift is required");
            RuleFor(x => x.HiringDocTypeId).NotEmpty().WithMessage("Hiring Doc Type is required");
            RuleFor(x => x.BirthDay).LessThan(DateTime.Today).WithMessage("Birthday must be in the past");
            RuleFor(x => x.HiringDate).LessThan(DateTime.Today).WithMessage("Hiring Date must be in the past");
            RuleFor(x => x.EmployeeType).NotEmpty().WithMessage("Employee Type is required");
        }
    }
}
