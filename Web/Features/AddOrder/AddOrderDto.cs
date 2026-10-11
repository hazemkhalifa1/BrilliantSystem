namespace BrilliantSystem.Web.Models;

/// <summary>
/// Mirrors Application.Features.AddOrders.Dtos.AddOrderDto (GET api/AddOrderRequest/{requestId}).
/// </summary>
public class AddOrderDto
{
    public Guid Id { get; set; }
    public int AddOrderNum { get; set; }
    public Guid RequestId { get; set; }
    public DateOnly ArrivedDate { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string RequestedByName { get; set; } = string.Empty;
    public List<AddOrderItemDto> AddOrderItemDtos { get; set; } = new();
}

/// <summary>
/// Mirrors Application.Features.AddOrders.Dtos.AddOrderItemDto.
/// </summary>
public class AddOrderItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public decimal Quantity { get; set; }
    public decimal? CostPrice { get; set; }
    public decimal? NewPrice { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
}

/// <summary>
/// Body of POST api/AddOrderRequest/create.
/// Mirrors Application.Features.AddOrderRequests.Commands.CreateAddOrderRequest.CreateAddOrderRequestCommand
/// (minus EmployeeId, which the API takes from the token).
/// </summary>
public class AddOrderSaveRequest
{
    public DateOnly ArrivedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public string? Description { get; set; }
    public List<AddOrderItemCommand> AddOrderItemDtos { get; set; } = new();
}

public class AddOrderItemCommand
{
    public decimal Quantity { get; set; }
    public decimal? Price { get; set; }
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
}