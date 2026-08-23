namespace BrilliantSystem.Domain.Entities
{
    public class ProductWarehouse : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public Product Product { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
        public decimal Stock { get; set; }
    }
}
