namespace BrilliantSystem.Web.Models;

public class StockSaveRequest
{
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public decimal Stock { get; set; }
}
