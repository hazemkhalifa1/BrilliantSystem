using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.AcceptAddOrderRequest
{
    public record AcceptAddOrderRequestCommand : ICommand<bool>
    {
        public Guid RequestId { get; set; }
        public Guid UserId { get; set; }
        public string RoleName { get; set; } = null!;
        public string? Comment { get; set; }
        public bool ConfirmPriceChanges { get; set; }
        public List<UpdateAddOrderItemDto> Items { get; set; } = new List<UpdateAddOrderItemDto>();
    }

    public class UpdateAddOrderItemDto
    {
        public Guid OrderItemId { get; set; }
        public Guid? WarehouseId { get; set; }
        public decimal NewPrice { get; set; }
    }
}

