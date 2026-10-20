using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class WarehouseService(ApiClient api)
{
    public async Task<int> GetCountAsync(CancellationToken ct = default)
        => await api.GetAsync<int?>("Warehouses/count", ct) ?? 0;

    public Task<List<WarehouseDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<List<WarehouseDto>>($"Warehouses?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    /// <summary>
    /// Lightweight Id + Name list (GET api/Warehouses/names) for dropdowns.
    /// </summary>
    public Task<List<WarehouseNameDto>?> GetNamesAsync(CancellationToken ct = default)
        => api.GetAsync<List<WarehouseNameDto>>("Warehouses/names", ct);

    public Task<WarehouseDetails?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<WarehouseDetails>($"Warehouses/{id}", ct);

    public Task<byte[]> ExportAsync(string? search = null, CancellationToken ct = default)
    {
        var url = "Warehouses/export";
        if (!string.IsNullOrWhiteSpace(search)) url += $"?search={Uri.EscapeDataString(search)}";
        return api.GetFileAsync(url, ct);
    }

    public Task<WarehouseDetails?> CreateAsync(WarehouseCreateRequest req, CancellationToken ct = default)
        => api.PostAsync<WarehouseCreateRequest, WarehouseDetails>("Warehouses", req, ct);

    public Task<WarehouseDetails?> UpdateAsync(Guid id, WarehouseUpdateRequest req, CancellationToken ct = default)
        => api.PutAsync<WarehouseUpdateRequest, WarehouseDetails>($"Warehouses/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Warehouses/{id}", ct);
}
