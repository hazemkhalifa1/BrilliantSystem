using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.CancelPurchaseOrderRequest
{
    public record CancelPurchaseOrderRequestCommand : ICommand<bool>
    {
        public Guid PurchaseOrderId { get; set; }
        public Guid UserId { get; set; }
    }
}