using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.RejectManufacturingOrderRequest
{
    public record RejectManufacturingOrderRequestCommand : ICommand<bool>
    {
        public Guid UserId { get; set; }
        public Guid RequestId { get; set; }
        public string RoleName { get; set; } = null!;
        public string? Comment { get; set; }
    }
}