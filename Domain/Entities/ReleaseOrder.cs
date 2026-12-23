namespace BrilliantSystem.Domain.Entities
{
    public class ReleaseOrder : BaseEntity
    {
        public int ReleaseOrderNum { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public List<ReleaseOrderItem> OrderItems { get; set; } = new List<ReleaseOrderItem>();
        public Guid? SheetOfferId { get; set; }
        public SheetOffer? SheetOffer { get; set; }
        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = null!;
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public Guid RequestId { get; set; }
        public Request Request { get; set; } = null!;
    }
}