namespace BrilliantSystem.Web.Models;

public class CreatePurchaseOrderRequest
{
    public Guid? SupplierId { get; set; }
    public DateOnly ArrivedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public int PurchaseOrderType { get; set; }
    public string? Description { get; set; }
    public List<CreatePurchaseOrderItemRequest> Items { get; set; } = new();
}
