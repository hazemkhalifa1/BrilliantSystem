using FluentValidation;

namespace BrilliantSystem.Application.Features.Employees.Queries.ExportEmployeeDetails
{
    public class ExportEmployeeDetailsQueryValidation : AbstractValidator<ExportEmployeeDetailsQuery>
    {
        public ExportEmployeeDetailsQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Employee Id is required");
        }
    }
}
