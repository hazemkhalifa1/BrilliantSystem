using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class InventoryTransactions : BaseEntity
    {
        public string Description { get; set; } = string.Empty;
        public DateOnly DateOfTransaction { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public decimal Quantity { get; set; }
        public TransactionType TransactionType { get; set; }

        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }

        public Product Product { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
    }
}
