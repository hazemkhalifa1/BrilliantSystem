namespace BrilliantSystem.Web.Models;

public class SupplierPurchaseOrderItem
{
    public Guid Id { get; set; }
    public int PurchaseOrderNum { get; set; }
    public decimal Amount { get; set; }
    public DateOnly ArrivedDate { get; set; }
    public string Payment { get; set; } = string.Empty;
    public int Status { get; set; }
}
