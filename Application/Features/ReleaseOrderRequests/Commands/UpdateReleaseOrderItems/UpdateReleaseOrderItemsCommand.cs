using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.UpdateReleaseOrderItems
{
    public record UpdateReleaseOrderItemsCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public DateOnly ReleaseDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public Guid CustomerId { get; set; }
        public List<UpdateReleaseOrderItemDto> AddOrderItemDtos { get; set; } = new List<UpdateReleaseOrderItemDto>();
    }

    public class UpdateReleaseOrderItemDto
    {
        public Guid OrderItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal? Price { get; set; }
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
    }
}