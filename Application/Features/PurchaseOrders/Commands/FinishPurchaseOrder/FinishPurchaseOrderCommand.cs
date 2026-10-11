using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.PurchaseOrders.Commands.FinishPurchaseOrder
{
    public record FinishPurchaseOrderCommand : ICommand<bool>
    {
        public Guid PurchaseOrderId { get; set; }
        public Guid UserId { get; set; }
    }
}