using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ProductWarehouses.Dtos;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Commands.CreateProductWarehouse
{
    public record CreateProductWarehouseCommand : IQuery<ProductWarehouseDto>
    {
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public decimal Stock { get; set; }
    }
}
