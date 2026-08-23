using FluentValidation;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeById
{
    public class GetEmployeeByIdQueryValidation : AbstractValidator<GetEmployeeByIdQuery>
    {
        public GetEmployeeByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
