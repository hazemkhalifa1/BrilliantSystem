namespace BrilliantSystem.Domain.Entities
{
    public class ReleaseOrder : BaseEntity
    {
        public DateOnly ReleaseDate { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public Guid SheetOfferId { get; set; }
        public SheetOffer SheetOffer { get; set; } = new SheetOffer();
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; } = new Customer();
    }
}