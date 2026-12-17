using FluentValidation;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetAllEmployees
{
    public class GetAllEmployeesQueryValidation : AbstractValidator<GetAllEmployeesQuery>
    {
        public GetAllEmployeesQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
            RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0.");
            RuleFor(x => x.EmployeeType)
                .NotEmpty().WithMessage("Employee Type is required.");
        }
    }
}
