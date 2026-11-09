namespace BrilliantSystem.Web.Models;

public class ProductSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExternalCode { get; set; } = string.Empty;
    public string InternalCode { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public Guid BrandId { get; set; }
    public Guid? CategoryId { get; set; }
    public string ProductType { get; set; } = "FinalProduct";
    public List<WarehouseStockInput> ProductWarehouseDtos { get; set; } = new();
    public List<Guid> AdditionalItemIds { get; set; } = new();
}
