using FluentValidation;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Queries.GetAllEmployeeHiringDocs
{
    public class GetAllEmployeeHiringDocsQueryValidation : AbstractValidator<GetAllEmployeeHiringDocsQuery>
    {
        public GetAllEmployeeHiringDocsQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
            RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0.");
        }
    }
}
