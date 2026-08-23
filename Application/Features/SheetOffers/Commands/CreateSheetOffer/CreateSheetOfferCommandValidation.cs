using BrilliantSystem.Application.Features.SheetOffers.Dtos;
using FluentValidation;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.CreateSheetOffer
{
    public class CreateSheetOfferCommandValidation : AbstractValidator<CreateSheetOfferCommand>
    {
        public CreateSheetOfferCommandValidation()
        {
            RuleFor(x => x.Entity)
                .NotEmpty();

            RuleFor(x => x.Code)
                .NotEmpty();

            RuleFor(x => x.CustomerId)
                .NotEmpty();

            RuleFor(x => x.TechEngineerId)
                .NotEmpty();

            RuleFor(x => x.GeneralManagerId)
                .NotEmpty();

            RuleFor(x => x.SheetOfferAreas)
                .NotEmpty();
        }
    }

    public class CreateSheetOfferAreasCommandValidation : AbstractValidator<CommandSheetOfferAreas>
    {
        public CreateSheetOfferAreasCommandValidation()
        {
            RuleFor(x => x.AreaName)
                .NotEmpty();

            RuleFor(x => x.SheetOfferAreaItems)
                .NotEmpty();
        }
    }

    public class CreateSheetOfferAreaItemsCommandValidation : AbstractValidator<CommandSheetOfferAreaItems>
    {
        public CreateSheetOfferAreaItemsCommandValidation()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty();

            RuleFor(x => x.Quantity)
                .NotEmpty()
                .GreaterThan(0);

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0);
        }
    }
}
