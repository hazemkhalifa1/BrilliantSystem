using FluentValidation;

namespace BrilliantSystem.Application.Features.SheetOffers.Queries.GetAllSheetOffers
{
    public class GetAllSheetOffersQueryValidation : AbstractValidator<GetAllSheetOffersQuery>
    {
        public GetAllSheetOffersQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
            RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0.");
        }
    }
}
