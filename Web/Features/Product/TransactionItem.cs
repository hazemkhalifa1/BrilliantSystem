namespace BrilliantSystem.Web.Models;

public class TransactionItem
{
    public string Id { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public decimal Quantity { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
}
