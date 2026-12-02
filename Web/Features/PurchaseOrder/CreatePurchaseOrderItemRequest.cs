namespace BrilliantSystem.Web.Models;

public class CreatePurchaseOrderItemRequest
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public decimal Price { get; set; }
}
