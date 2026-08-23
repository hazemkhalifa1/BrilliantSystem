using FluentValidation;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.UpdateSheetOffer
{
    public class UpdateSheetOfferCommandValidation : AbstractValidator<UpdateSheetOfferCommand>
    {
        public UpdateSheetOfferCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Entity).NotEmpty();
            RuleFor(x => x.Code).NotEmpty();
            RuleFor(x => x.CustomerId).NotEmpty();
            RuleFor(x => x.TechEngineerId).NotEmpty();
            RuleFor(x => x.GeneralManagerId).NotEmpty();
            RuleFor(x => x.SheetOfferAreas).NotEmpty();
        }
    }
}
