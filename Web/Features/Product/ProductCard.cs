namespace BrilliantSystem.Web.Models;

public class ProductCard
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExternalCode { get; set; } = string.Empty;
    public string InternalCode { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string ProductType { get; set; } = string.Empty;
    public decimal Stock { get; set; }
    public List<ProductWarehouseStock> ProductWarehouseDtos { get; set; } = new();
    public List<TransactionItem> TransactionDtos { get; set; } = new();
}
