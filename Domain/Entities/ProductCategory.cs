namespace BrilliantSystem.Domain.Entities
{
    public class ProductCategory : BaseEntity
    {
        public string Name { get; set; } = null!;
        public Guid BrandId { get; set; }
        public Brand Brand { get; set; } = null!;

        /// <summary>Null for a root category; otherwise the parent in the brand's category tree.</summary>
        public Guid? ParentCategoryId { get; set; }
        public List<Sector> Sectors { get; set; } = new List<Sector>();
        public ProductCategory? Parent { get; set; }
        public List<ProductCategory> Children { get; set; } = new List<ProductCategory>();

        public List<Product> Products { get; set; } = new List<Product>();
    }
}
