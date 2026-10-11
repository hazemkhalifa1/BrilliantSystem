using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class PurchaseOrderService(ApiClient api)
{
    public Task<PagedDto<PurchaseOrderDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<PurchaseOrderDto>>($"PurchaseOrder?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<PurchaseOrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<PurchaseOrderDto>($"PurchaseOrder/{id}", ct);

    public Task<bool> CreateRequestAsync(CreatePurchaseOrderRequest req, CancellationToken ct = default)
        => api.PostAsync<CreatePurchaseOrderRequest, bool>("PurchaseOrderRequest/create", req, ct);

    public Task<bool> FinishAsync(Guid purchaseOrderId, CancellationToken ct = default)
        => api.PostAsync<FinishPurchaseOrderRequest, bool>("PurchaseOrder/finish", new FinishPurchaseOrderRequest { PurchaseOrderId = purchaseOrderId }, ct);

    public Task<bool> CancelAsync(Guid purchaseOrderId, CancellationToken ct = default)
        => api.PostAsync<object, bool>($"PurchaseOrderRequest/cancel/{purchaseOrderId}", new { }, ct);
}