using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;

namespace BrilliantSystem.Application.Features.SheetOffers.Queries.GetAllSheetOffers
{
    public record GetAllSheetOffersQuery : IQuery<PagedResult<SheetOfferDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
