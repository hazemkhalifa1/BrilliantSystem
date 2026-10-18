namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Dtos
{
    public class ReleaseOrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public decimal? Price { get; set; }
        public decimal Quantity { get; set; }
        public string ProductName { get; set; } = null!;
        public string WarehouseName { get; set; } = null!;
    }
}