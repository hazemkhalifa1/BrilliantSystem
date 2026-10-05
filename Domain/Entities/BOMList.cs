namespace BrilliantSystem.Domain.Entities
{
    public class BOMList : BaseEntity
    {
        public string Name { get; set; } = null!;
        public Guid FinalProductId { get; set; }
        public Product FinalProduct { get; set; } = null!;
        public List<BOMListItem> BOMListItems { get; set; } = null!;
    }
}
