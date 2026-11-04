namespace BrilliantSystem.Domain.Entities
{
    public class ProductCategory : BaseEntity
    {
        public string Name { get; set; } = null!;
        public Guid BrandId { get; set; }
        public Brand Brand { get; set; } = null!;
        public List<Product> Products { get; set; } = new List<Product>();
    }
}
