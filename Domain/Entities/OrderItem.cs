namespace BrilliantSystem.Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public decimal Quantity { get; set; }
        public decimal? Price { get; set; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public Guid? WarehouseId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }
        public Warehouse? Warehouse { get; set; }
        public Guid? ReleaseOrderId { get; set; }
        public ReleaseOrder? ReleaseOrder { get; set; }

    }
}