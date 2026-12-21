using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class AddOrderService(ApiClient api)
{
    /// <summary>
    /// Index of Add Orders (approved orders plus my own in-progress ones).
    /// Route: GET api/AddOrderRequest -> AddOrderRequestController.Get
    /// </summary>
    public Task<PagedDto<AddOrderDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<AddOrderDto>>($"AddOrderRequest?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    /// <summary>
    /// Detail of one Add Order by its AddOrder Id.
    /// Route: GET api/AddOrderRequest/{id} -> AddOrderRequestController.GetByRequestId
    /// </summary>
    public Task<AddOrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<AddOrderDto>($"AddOrderRequest/{id}", ct);
    public Task<AddOrderDto?> GetByRequestIdAsync(Guid requestId, CancellationToken ct = default)
        => api.GetAsync<AddOrderDto>($"AddOrderRequest/request/{requestId}", ct);

    /// <summary>
    /// Saves the order lines + arrived date (AddOrder-Id based).
    /// Route: POST api/AddOrderRequest/{id}/items/update -> AddOrderRequestController.UpdateItems
    /// </summary>
    public Task<bool> UpdateItemsAsync(Guid id, DateOnly arrivedDate, IEnumerable<AddOrderItemDto> items, CancellationToken ct = default)
    {
        var body = new
        {
            ArrivedDate = arrivedDate,
            AddOrderItemDtos = items.Select(i => new
            {
                OrderItemId = i.Id,
                NewPrice = i.NewPrice,
                Quantity = i.Quantity,
                Price = i.CostPrice,
                ProductId = i.ProductId,
                WarehouseId = i.WarehouseId
            }).ToList()
        };

        return api.PostAsync<object, bool>($"AddOrderRequest/{id}/items/update", body, ct);
    }

    /// <summary>
    /// Submits an Add Order for approval (creates the Request + the AddOrder).
    /// Route: POST api/AddOrderRequest/create -> AddOrderRequestController.Create
    /// </summary>
    public Task<bool> CreateWithRequestAsync(AddOrderSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<AddOrderSaveRequest, bool>("AddOrderRequest/create", req, ct);

    /// <summary>
    /// Cancels the Add Order (by its AddOrder Id) + the underlying request workflow.
    /// Route: POST api/AddOrderRequest/{id}/cancel -> AddOrderRequestController.Cancel
    /// </summary>
    public Task<bool> CancelAsync(Guid addOrderId, CancellationToken ct = default)
        => api.PostAsync<object, bool>($"AddOrderRequest/{addOrderId}/cancel", new { }, ct);

    /// <summary>
    /// Rejects the Add Order request (by RequestId) from the decision panel.
    /// Route: POST api/AddOrderRequest/{requestId}/reject -> AddOrderRequestController.Reject
    /// </summary>
    public Task<bool> RejectAsync(Guid requestId, string? comment = null, CancellationToken ct = default)
    {
        var qs = string.IsNullOrWhiteSpace(comment) ? string.Empty : $"?comment={Uri.EscapeDataString(comment)}";
        return api.PostAsync<object, bool>($"AddOrderRequest/{requestId}/reject{qs}", new { }, ct);
    }
}