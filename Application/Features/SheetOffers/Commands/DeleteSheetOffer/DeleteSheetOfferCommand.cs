using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.DeleteSheetOffer
{
    public record DeleteSheetOfferCommand(Guid Id) : IQuery<bool>;
}
