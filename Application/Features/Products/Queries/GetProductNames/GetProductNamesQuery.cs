using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Products.Queries.GetProductNames
{
    /// <summary>
    /// Lightweight product lookup used by dropdowns (GET api/Products/names).
    /// When <paramref name="ProductType"/> is supplied the list is narrowed to
    /// that type; leaving it null returns every product.
    /// </summary>
    public record GetProductNamesQuery(ProductType? ProductType = null) : IQuery<List<ProductNameDto>>;
}
