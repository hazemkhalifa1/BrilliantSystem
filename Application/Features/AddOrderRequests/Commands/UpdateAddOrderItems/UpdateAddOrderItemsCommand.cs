using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.UpdateAddOrderItems
{
    public record UpdateAddOrderItemsCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public DateOnly ArrivedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public List<UpdateAddOrderItemDto> AddOrderItemDtos { get; set; } = new List<UpdateAddOrderItemDto>();
    }

    public class UpdateAddOrderItemDto
    {
        public Guid OrderItemId { get; set; }
        public decimal? NewPrice { get; set; }
        public decimal Quantity { get; set; }
        public decimal? Price { get; set; }
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
    }
}
