namespace BrilliantSystem.Application.Features.AddOrders.Dtos
{
    public class AddOrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public decimal Quantity { get; set; }
        public decimal? CostPrice { get; set; }
        public decimal? NewPrice { get; set; }
        public string ProductName { get; set; } = null!;
        public string WarehouseName { get; set; } = null!;
    }
}