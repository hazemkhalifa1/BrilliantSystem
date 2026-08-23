using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;

namespace BrilliantSystem.Application.Features.SheetOffers.Queries.GetSheetOfferById
{
    public record GetSheetOfferByIdQuery(Guid Id) : IQuery<SheetOfferDto>;
}
