namespace BrilliantSystem.Domain.Entities
{
    public class AddOrder : BaseEntity
    {
        public DateOnly ArrivedDate { get; set; }
        public Guid WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; } = null!;
        public List<OrderItem> OrderItems { get; set; } = null!;

    }
}