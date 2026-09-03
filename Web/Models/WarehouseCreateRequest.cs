namespace BrilliantSystem.Web.Models;

public class WarehouseCreateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;

    [System.Text.Json.Serialization.JsonPropertyName("productWarehouses")]
    public List<ProductStockForWarehouse> ProductWarehouses { get; set; } = new();
}
