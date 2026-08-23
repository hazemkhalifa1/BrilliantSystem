using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ProductWarehouses.Dtos;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Commands.UpdateProductWarehouse
{
    public record UpdateProductWarehouseCommand : IQuery<ProductWarehouseDto>
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public decimal Stock { get; set; }
    }
}
