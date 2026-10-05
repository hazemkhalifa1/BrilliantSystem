namespace BrilliantSystem.Domain.Entities
{
    public class AddOrder : BaseEntity
    {
        public DateOnly ArrivedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public List<AddOrderItem> OrderItems { get; set; } = null!;
        public Guid RequestId { get; set; }
        public Request Request { get; set; } = null!;

    }
}