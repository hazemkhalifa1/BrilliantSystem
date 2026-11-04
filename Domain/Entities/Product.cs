using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string ExternalCode { get; set; } = string.Empty;
        public ProductType ProductType { get; set; }
        public string InternalCode { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string Description { get; set; } = string.Empty;
        public Guid BrandId { get; set; }

        /// <summary>
        /// Nullable so existing products (and brands without categories) keep working;
        /// the UI requires it when the selected brand defines categories.
        /// </summary>
        public Guid? CategoryId { get; set; }
        public ProductCategory Category { get; set; } = null!;
        public Brand Brand { get; set; } = null!;
        public List<ProductWarehouse> ProductWarehouses { get; set; } = new List<ProductWarehouse>();
        public List<InventoryTransactions> Transactions { get; set; } = new List<InventoryTransactions>();
    }
}
