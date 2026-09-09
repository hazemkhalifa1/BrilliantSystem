namespace BrilliantSystem.Web.Models;

public class BomListItemDto
{
    public Guid ComponentProductId { get; set; }
    public string ComponentProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
}
