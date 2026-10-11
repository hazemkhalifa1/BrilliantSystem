namespace BrilliantSystem.Web.Models;

/// <summary>
/// Mirrors Application.Features.ReleaseOrderRequests.Dtos.ReleaseOrderDto (GET api/ReleaseOrder).
/// </summary>
public class ReleaseOrderDto
{
    public Guid Id { get; set; }
    public int ReleaseOrderNum { get; set; }
    public Guid RequestId { get; set; }
    public Guid CustomerId { get; set; }
    public DateOnly ReleaseDate { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string RequestedByName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public List<ReleaseOrderItemDto> ReleaseOrderItemDtos { get; set; } = new();
}

/// <summary>
/// Mirrors Application.Features.ReleaseOrderRequests.Dtos.ReleaseOrderItemDto.
/// </summary>
public class ReleaseOrderItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public decimal Quantity { get; set; }
    public decimal? Price { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
}

/// <summary>
/// Body of POST api/ReleaseOrder/create.
/// Mirrors Application.Features.ReleaseOrderRequests.Commands.CreateReleaseOrderRequest.CreateReleaseOrderRequestCommand
/// (minus EmployeeId, which the API takes from the token).
/// </summary>
public class ReleaseOrderSaveRequest
{
    public DateOnly ReleaseDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public Guid CustomerId { get; set; }
    public string? Description { get; set; }
    public List<ReleaseOrderItemCommand> AddOrderItemDtos { get; set; } = new();
}

public class ReleaseOrderItemCommand
{
    public decimal Quantity { get; set; }
    public decimal? Price { get; set; }
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
}