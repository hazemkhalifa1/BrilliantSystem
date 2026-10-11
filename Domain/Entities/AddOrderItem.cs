namespace BrilliantSystem.Domain.Entities
{
    public class AddOrderItem : OrderItem
    {
        public Guid AddOrderId { get; set; }
        public AddOrder AddOrder { get; set; } = null!;
        public decimal? NewPrice { get; set; }
    }
}