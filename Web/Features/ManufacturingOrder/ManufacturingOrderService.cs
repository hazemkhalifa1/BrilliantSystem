using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class ManufacturingOrderService(ApiClient api)
{
    public Task<PagedDto<ManufacturingOrderDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<ManufacturingOrderDto>>($"ManufacturingOrder?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<ManufacturingOrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<ManufacturingOrderDto>($"ManufacturingOrder/{id}", ct);

    public Task<bool> CreateWithRequestAsync(ManufacturingOrderSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<ManufacturingOrderSaveRequest, bool>("ManufacturingOrderRequest/create", req, ct);

    public Task<bool> FinishAsync(Guid manufacturingOrderId, Guid wareHouseId, CancellationToken ct = default)
        => api.PostAsync<FinishManufacturingOrderRequest, bool>("ManufacturingOrder/finish", new FinishManufacturingOrderRequest { ManufacturingOrderId = manufacturingOrderId, WareHouseId = wareHouseId }, ct);

    public Task<ManufacturingOrderDto?> UpdateAsync(Guid id, ManufacturingOrderSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<ManufacturingOrderSaveRequest, ManufacturingOrderDto>($"ManufacturingOrder/{id}", req, ct);
}