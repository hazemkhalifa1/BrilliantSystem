namespace BrilliantSystem.Web.Models;

public class WarehouseDetails
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public List<WarehouseProductStock> ProductWarehouseDtos { get; set; } = new();
}
