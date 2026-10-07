using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.AcceptReleaseOrderRequest
{
    public record AcceptReleaseOrderRequestCommand : ICommand<bool>
    {
        public Guid RequestId { get; set; }
        public Guid UserId { get; set; }
        public string RoleName { get; set; } = null!;
        public string? Comment { get; set; }
        public bool ConfirmPriceChanges { get; set; }
        public List<UpdateReleaseOrderItemDto> Items { get; set; } = new List<UpdateReleaseOrderItemDto>();
    }

    public class UpdateReleaseOrderItemDto
    {
        public Guid OrderItemId { get; set; }
        public decimal NewPrice { get; set; }
    }
}