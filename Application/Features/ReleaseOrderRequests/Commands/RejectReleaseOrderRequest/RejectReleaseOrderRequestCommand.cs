using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.RejectReleaseOrderRequest
{
    public record RejectReleaseOrderRequestCommand : ICommand<bool>
    {
        public Guid RequestId { get; set; }
        public Guid UserId { get; set; }
        public string RoleName { get; set; } = null!;
        public string? Comment { get; set; }
    }
}