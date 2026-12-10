using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Dtos;

namespace BrilliantSystem.Application.Features.Products.Queries;

public record GetProductsQuery : IQuery<PagedResult<ProductIndexDto>>
{
    public Guid? BrandId { get; set; }

    /// <summary>Optional category filter; can be combined with BrandId or used alone.</summary>
    public Guid? CategoryId { get; set; }

    /// <summary>When true, the category filter also matches products of its sub-categories (any depth).</summary>
    public bool IncludeSubCategories { get; set; }

    /// <summary>Optional sector filter, matched through the product's category.</summary>
    public Guid? SectorId { get; set; }

    public string? Search { get; set; }

    /// <summary>Optional product type filter: FinalProduct or SparePart.</summary>
    public string? ProductType { get; set; }

    /// <summary>Column key to order by: name, internalcode, externalcode, brand, type, purchaseprice, sellingprice, stock.</summary>
    public string? SortBy { get; set; }

    public bool SortDescending { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public bool CanViewPrice { get; set; }
}
