namespace BrilliantSystem.Web.Models;

public class ManufacturingOrderDto
{
    public Guid Id { get; set; }
    public int ManufacturingOrderNum { get; set; }
    public Guid BOMListId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateOnly? PlannedDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public int Status { get; set; }
    public Guid? RequestId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ManufacturingOrderSaveRequest
{
    public Guid BOMListId { get; set; }
    public int Quantity { get; set; }
    public DateOnly? PlannedDate { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public class FinishManufacturingOrderRequest
{
    public Guid ManufacturingOrderId { get; set; }
    public Guid WareHouseId { get; set; }
}