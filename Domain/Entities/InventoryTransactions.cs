using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class InventoryTransactions : BaseEntity
    {
        public Product Product { get; set; } = null!;
        public Guid ProductId { get; set; }
        public DateOnly DateOfTransaction { get; set; }
        public Warehouse Warehouse { get; set; } = null!;
        public Guid WarehouseId { get; set; }
        public decimal Quantity { get; set; }
        public TransactionType TransactionType { get; set; }
        public Customer Customer { get; set; } = null!;
        public Guid CustomerId { get; set; }
    }
}
