using FluentValidation;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Queries.GetEmployeeHiringDocById
{
    public class GetEmployeeHiringDocByIdQueryValidation : AbstractValidator<GetEmployeeHiringDocByIdQuery>
    {
        public GetEmployeeHiringDocByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
