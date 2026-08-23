using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ProductWarehouses.Dtos;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Queries.GetProductWarehouses
{
    public record GetProductWarehousesQuery : IQuery<IReadOnlyList<ProductWarehouseDto>>
    {
        public string? Search { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}
