using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class PurchaseOrder : BaseEntity
    {
        public int PurchaseOrderNum { get; set; }
        public decimal Amount { get; set; }
        public DateOnly ArrivedDate { get; set; }
        public string Payment { get; set; } = string.Empty;
        public Guid? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }
        public string? FilePath { get; set; }
        public PurchaseOrderType PurchaseOrderType { get; set; }
        public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Planned;

        public Guid? RequestId { get; set; }
        public Request? Request { get; set; } = null!;

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}