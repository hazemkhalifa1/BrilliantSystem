using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ProductWarehouses.Dtos;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Queries.GatProductWarehousesById
{
    public record GetProductWarehouseByIdQurey : IQuery<ProductWarehouseDto>
    {
        public Guid Id { get; init; }
    }
}
