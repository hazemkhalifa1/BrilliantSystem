using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.CancelReleaseOrder
{
    public record CancelReleaseOrderCommand : ICommand<bool>
    {
        public Guid ReleaseOrderId { get; set; }
        public Guid UserId { get; set; }
    }
}