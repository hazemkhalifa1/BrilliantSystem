namespace BrilliantSystem.Web.Models;

public class WarehouseUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public List<ProductStockForWarehouse> ProductWarehouseDtos { get; set; } = new();
}
