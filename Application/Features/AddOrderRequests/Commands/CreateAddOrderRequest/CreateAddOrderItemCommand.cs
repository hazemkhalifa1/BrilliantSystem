namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.CreateAddOrderRequest
{
    public class CreateAddOrderItemCommand
    {
        public decimal Quantity { get; set; }
        public decimal? Price { get; set; }
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
    }
}
