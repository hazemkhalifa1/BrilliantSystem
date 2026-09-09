using FluentValidation;

namespace BrilliantSystem.Application.Features.Employees.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommandValidation : AbstractValidator<UpdateEmployeeCommand>
    {
        public UpdateEmployeeCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.DepartmentId).NotEmpty();
            RuleFor(x => x.ShiftId).NotEmpty();
            RuleFor(x => x.HiringDocTypeId).NotEmpty();
            RuleFor(x => x.Salary).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Age).GreaterThan(0);
        }
    }
}
