namespace BrilliantSystem.Domain.Entities
{
    public class Brand : BaseEntity
    {
        public string Name { get; set; } = null!;
        public Guid? SectorId { get; set; }
        public Sector? Sector { get; set; } = null!;
        public List<Product> Products { get; set; } = null!;
        public List<ProductCategory> Categories { get; set; } = null!;
    }
}
