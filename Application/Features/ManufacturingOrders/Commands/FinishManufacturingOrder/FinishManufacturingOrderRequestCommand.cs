using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Commands.FinishManufacturingOrder
{
    public record FinishManufacturingOrderCommand : ICommand<bool>
    {
        public Guid ManufacturingOrderId { get; set; }
        public Guid UserId { get; set; }
        public Guid WareHouseId { get; set; }

    }
}
