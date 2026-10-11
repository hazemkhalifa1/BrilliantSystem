using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.AcceptPurchaseOrderRequest
{
    public record AcceptPurchaseOrderRequestCommand : ICommand<bool>
    {
        public Guid UserId { get; set; }
        public Guid RequestId { get; set; }
        public string RoleName { get; set; } = null!;
        public string? Comment { get; set; }
    }
}