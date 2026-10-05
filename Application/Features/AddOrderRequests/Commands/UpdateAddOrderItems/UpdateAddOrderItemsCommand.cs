using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.UpdateAddOrderItems
{
    public record UpdateAddOrderItemsCommand : ICommand<bool>
    {
        public Guid RequestId { get; set; }
        public List<UpdateAddOrderItemDto> Items { get; set; } = new List<UpdateAddOrderItemDto>();
    }

    public class UpdateAddOrderItemDto
    {
        public Guid OrderItemId { get; set; }
        public decimal? NewPrice { get; set; }
    }
}
