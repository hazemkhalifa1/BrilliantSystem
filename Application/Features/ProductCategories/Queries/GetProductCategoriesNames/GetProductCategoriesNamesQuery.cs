using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.ProductCategories.Queries.GetProductCategoriesNames
{
    /// <summary>
    /// Lightweight category lookup used by dropdowns (GET api/ProductCategories/names).
    /// When BrandId is supplied the list is narrowed to that brand's categories.
    /// </summary>
    public record GetProductCategoriesNamesQuery(Guid? BrandId = null, Guid? SectorId = null) : IQuery<List<ItemNameDto>>;
}
