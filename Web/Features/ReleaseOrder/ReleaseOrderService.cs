using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class ReleaseOrderService(ApiClient api)
{
    /// <summary>
    /// Index of Release Orders (approved orders plus my own in-progress ones).
    /// Route: GET api/ReleaseOrder -> ReleaseOrderController.Get
    /// </summary>
    public Task<PagedDto<ReleaseOrderDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<ReleaseOrderDto>>($"ReleaseOrder?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    /// <summary>
    /// Detail of one Release Order by its ReleaseOrder Id.
    /// Route: GET api/ReleaseOrder/{id} -> ReleaseOrderController.GetByReleaseOrderId
    /// </summary>
    public Task<ReleaseOrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<ReleaseOrderDto>($"ReleaseOrder/{id}", ct);
    public Task<ReleaseOrderDto?> GetByRequestIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<ReleaseOrderDto>($"ReleaseOrder/request/{id}", ct);

    /// <summary>
    /// Saves the order lines + release date + project (ReleaseOrder-Id based).
    /// Route: POST api/ReleaseOrder/{id}/items/update -> ReleaseOrderController.UpdateItems
    /// </summary>
    public Task<bool> UpdateItemsAsync(Guid id, DateOnly releaseDate, Guid projectId, IEnumerable<ReleaseOrderItemDto> items, CancellationToken ct = default)
    {
        var body = new
        {
            ReleaseDate = releaseDate,
            ProjectId = projectId,
            AddOrderItemDtos = items.Select(i => new
            {
                OrderItemId = i.Id,
                Quantity = i.Quantity,
                Price = i.Price,
                ProductId = i.ProductId,
                WarehouseId = i.WarehouseId
            }).ToList()
        };

        return api.PostAsync<object, bool>($"ReleaseOrder/{id}/items/update", body, ct);
    }

    /// <summary>
    /// Submits a Release Order for approval (creates the Request + the ReleaseOrder).
    /// Route: POST api/ReleaseOrder/create -> ReleaseOrderController.Create
    /// </summary>
    public Task<bool> CreateWithRequestAsync(ReleaseOrderSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<ReleaseOrderSaveRequest, bool>("ReleaseOrder/create", req, ct);

    /// <summary>
    /// Cancels the Release Order (by its ReleaseOrder Id) + the underlying request workflow.
    /// Route: POST api/ReleaseOrder/{id}/cancel -> ReleaseOrderController.Cancel
    /// </summary>
    public Task<bool> CancelAsync(Guid releaseOrderId, CancellationToken ct = default)
        => api.PostAsync<object, bool>($"ReleaseOrder/{releaseOrderId}/cancel", new { }, ct);

    /// <summary>
    /// Rejects the Release Order request (by RequestId) from the decision panel.
    /// Route: POST api/ReleaseOrder/{requestId}/reject -> ReleaseOrderController.Reject
    /// </summary>
    public Task<bool> RejectAsync(Guid requestId, string? comment = null, CancellationToken ct = default)
    {
        var qs = string.IsNullOrWhiteSpace(comment) ? string.Empty : $"?comment={Uri.EscapeDataString(comment)}";
        return api.PostAsync<object, bool>($"ReleaseOrder/{requestId}/reject{qs}", new { }, ct);
    }
}