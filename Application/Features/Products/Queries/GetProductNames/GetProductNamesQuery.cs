using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Products.Queries.GetProductNames
{
    /// <summary>
    /// Lightweight product lookup used by dropdowns (GET api/Products/names).
    /// Supports optional filtering by <paramref name="ProductType"/>,
    /// <paramref name="CategoryId"/> (including sub-categories), and
    /// <paramref name="SectorId"/> (including sub-sectors).
    /// </summary>
    public record GetProductNamesQuery(
        ProductType? ProductType = null,
        Guid? CategoryId = null,
        Guid? SectorId = null) : IQuery<List<ProductNameDto>>;
}
