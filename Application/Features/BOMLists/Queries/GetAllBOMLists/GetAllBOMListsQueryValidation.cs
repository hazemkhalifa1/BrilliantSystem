using FluentValidation;

namespace BrilliantSystem.Application.Features.BOMLists.Queries.GetAllBOMLists
{
    public class GetAllBOMListsQueryValidation : AbstractValidator<GetAllBOMListsQuery>
    {
        public GetAllBOMListsQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
            RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0.");
        }
    }
}
