using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Dtos;

namespace BrilliantSystem.Application.Features.Products.Queries;

public record GetProductsQuery : IQuery<IReadOnlyList<ProductDto>>
{
    public Guid? BrandId { get; set; }
    public string? Search { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}
