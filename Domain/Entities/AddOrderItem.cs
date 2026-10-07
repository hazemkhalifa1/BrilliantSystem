namespace BrilliantSystem.Domain.Entities
{
    public class AddOrderItem : OrderItem
    {
        public Guid AddOrderId { get; set; }
        public AddOrder AddOrder { get; set; } = null!;
        public decimal? Price { get; set; }
        public decimal? NewPrice { get; set; }
    }
}