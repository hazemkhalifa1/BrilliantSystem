namespace BrilliantSystem.Web.Models;

public class WarehouseProductStock
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Stock { get; set; }
}
