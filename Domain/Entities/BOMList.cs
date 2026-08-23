namespace BrilliantSystem.Domain.Entities
{
    public class BOMList : BaseEntity
    {
        public string Name { get; set; } = null!;
        public Guid FinalProductId { get; set; }
        public Guid? ManufacturingOrderId { get; set; }
        public ManufacturingOrder? ManufacturingOrder { get; set; }
        public Product? FinalProduct { get; set; }
        public List<BOMListItem> BOMListItems { get; set; } = null!;
    }
}
