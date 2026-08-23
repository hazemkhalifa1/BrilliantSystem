namespace BrilliantSystem.Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public decimal Quantity { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }
        public Guid AddOrderId { get; set; }
        public AddOrder? AddOrder { get; set; }
        public Guid ReleaseOrderId { get; set; }
        public ReleaseOrder? ReleaseOrder { get; set; }
        public Product Product { get; set; } = new Product();
        public Warehouse Warehouse { get; set; } = new Warehouse();

    }
}