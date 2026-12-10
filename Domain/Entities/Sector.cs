namespace BrilliantSystem.Domain.Entities
{
    public class Sector : BaseEntity
    {
        public string Name { get; set; } = null!;
        public Guid? ParentSectorId { get; set; }
        public Sector? Parent { get; set; }
        public List<Sector> Children { get; set; } = new List<Sector>();
        public List<ProductCategory> Categories { get; set; } = new List<ProductCategory>();
    }
}
