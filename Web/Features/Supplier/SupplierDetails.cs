namespace BrilliantSystem.Web.Models;

public class SupplierDetails
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int SupplierType { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public List<SupplierPurchaseOrderItem> PurchaseOrders { get; set; } = new();
}
