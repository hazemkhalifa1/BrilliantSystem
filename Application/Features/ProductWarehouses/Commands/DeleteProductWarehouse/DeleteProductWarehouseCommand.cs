using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Commands.DeleteProductWarehouse
{
    public record DeleteProductWarehouseCommand : IQuery<bool>
    {
        public Guid Id { get; set; }
    }
}
