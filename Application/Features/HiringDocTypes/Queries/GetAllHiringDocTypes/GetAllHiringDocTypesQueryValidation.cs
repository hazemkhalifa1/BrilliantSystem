using FluentValidation;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Queries.GetAllHiringDocTypes
{
    public class GetAllHiringDocTypesQueryValidation : AbstractValidator<GetAllHiringDocTypesQuery>
    {
        public GetAllHiringDocTypesQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
            RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0.");
        }
    }
}
