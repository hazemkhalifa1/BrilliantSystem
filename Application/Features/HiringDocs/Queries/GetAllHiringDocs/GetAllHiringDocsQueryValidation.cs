using FluentValidation;

namespace BrilliantSystem.Application.Features.HiringDocs.Queries.GetAllHiringDocs
{
    public class GetAllHiringDocsQueryValidation : AbstractValidator<GetAllHiringDocsQuery>
    {
        public GetAllHiringDocsQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
            RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0.");
        }
    }
}
