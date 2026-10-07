namespace BrilliantSystem.Domain.Entities
{
    public class ReleaseOrderItem : OrderItem
    {
        public decimal? Price { get; set; }
        public Guid ReleaseOrderId { get; set; }
        public ReleaseOrder ReleaseOrder { get; set; } = null!;
    }
}