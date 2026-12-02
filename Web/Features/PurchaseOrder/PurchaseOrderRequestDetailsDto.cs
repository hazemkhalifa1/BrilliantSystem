using BrilliantSystem.Web.Services;

namespace BrilliantSystem.Web.Models;

public class PurchaseOrderRequestDetailsDto
{
    public RequestDto RequestDto { get; set; } = null!;
    public PurchaseOrderDto PurchaseOrderDto { get; set; } = null!;
}
