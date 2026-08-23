using FluentValidation;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.DeleteSheetOffer
{
    public class DeleteSheetOfferCommandValidation : AbstractValidator<DeleteSheetOfferCommand>
    {
        public DeleteSheetOfferCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
