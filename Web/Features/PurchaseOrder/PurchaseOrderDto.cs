namespace BrilliantSystem.Web.Models;

public class PurchaseOrderDto
{
    public Guid Id { get; set; }
    public int PurchaseOrderNum { get; set; }
    public int Status { get; set; }
    public decimal Amount { get; set; }
    public DateOnly ArrivedDate { get; set; }
    public Guid SupplierId { get; set; }
    public string Payment { get; set; } = string.Empty;
    public int PurchaseOrderType { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public Guid? RequestId { get; set; }
    public string? FilePath { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<PurchaseOrderItemDto> Items { get; set; } = new();
}
