using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;

namespace BrilliantSystem.Application.Features.SheetOffers.Queries.GetAllSheetOffers
{
    /// <summary>
    /// Sheet offers list, grouped by project: the newest revision of every
    /// group comes first and the older revisions are nested under it.
    /// </summary>
    public record GetAllSheetOffersQuery : IQuery<SheetOfferFamilyPageDto>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
