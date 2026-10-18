namespace BrilliantSystem.Domain.Entities
{
    public class ReleaseOrderItem : OrderItem
    {
        public Guid ReleaseOrderId { get; set; }
        public ReleaseOrder ReleaseOrder { get; set; } = null!;
    }
}