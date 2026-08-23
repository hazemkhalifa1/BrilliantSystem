namespace BrilliantSystem.Domain.Entities
{
    public class ManufacturingOrder : BaseEntity
    {
        public decimal Quantity { get; set; }
        public Guid BOMListId { get; set; }
        public BOMList? BOMList { get; set; }
    }
}
