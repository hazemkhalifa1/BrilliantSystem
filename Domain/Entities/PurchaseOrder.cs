namespace BrilliantSystem.Domain.Entities
{
    public class PurchaseOrder : BaseEntity
    {
        public decimal Amount { get; set; }
        public DateOnly ArrivedDate { get; set; }
        public Guid SupplierId { get; set; }
        public Supplier Supplier { get; set; } = null!;
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
