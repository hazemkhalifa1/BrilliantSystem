namespace BrilliantSystem.Web.Models;

public class ProductSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExternalCode { get; set; } = string.Empty;
    public string InternalCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public Guid BrandId { get; set; }
    public string ProductType { get; set; } = "FinalProduct";
    public List<WarehouseStockInput> ProductWarehouseDtos { get; set; } = new();
}
