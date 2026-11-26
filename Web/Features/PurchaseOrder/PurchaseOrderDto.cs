using BrilliantSystem.Web.Services;

namespace BrilliantSystem.Web.Models;

public class PurchaseOrderDto
{
    public Guid Id { get; set; }
    public int PurchaseOrderNum { get; set; }
    public int Status { get; set; }
    public decimal Amount { get; set; }
    public DateOnly ArrivedDate { get; set; }
    public Guid SupplierId { get; set; }
    public int PurchaseOrderType { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public Guid? RequestId { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<PurchaseOrderItemDto> Items { get; set; } = new();
}

public class PurchaseOrderItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public Guid? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
    public decimal Quantity { get; set; }
    public decimal? Price { get; set; }
}

public class PurchaseOrderRequestDetailsDto
{
    public RequestDto RequestDto { get; set; } = null!;
    public PurchaseOrderDto PurchaseOrderDto { get; set; } = null!;
}

public class CreatePurchaseOrderRequest
{
    public Guid? SupplierId { get; set; }
    public DateOnly ArrivedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public int PurchaseOrderType { get; set; }
    public string? Description { get; set; }
    public List<CreatePurchaseOrderItemRequest> Items { get; set; } = new();
}

public class CreatePurchaseOrderItemRequest
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public decimal Price { get; set; }
}

public class FinishPurchaseOrderRequest
{
    public Guid PurchaseOrderId { get; set; }
}