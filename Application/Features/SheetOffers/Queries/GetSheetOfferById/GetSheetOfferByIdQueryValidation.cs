using FluentValidation;

namespace BrilliantSystem.Application.Features.SheetOffers.Queries.GetSheetOfferById
{
    public class GetSheetOfferByIdQueryValidation : AbstractValidator<GetSheetOfferByIdQuery>
    {
        public GetSheetOfferByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
