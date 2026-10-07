using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class SupplierService(ApiClient api)
{
    public Task<List<SupplierDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<List<SupplierDto>>($"Suppliers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    /// <summary>
    /// Lightweight Id + Name list (GET api/Suppliers/names) for dropdowns.
    /// </summary>
    public Task<List<SupplierNameDto>?> GetNamesAsync(CancellationToken ct = default)
        => api.GetAsync<List<SupplierNameDto>>("Suppliers/names", ct);

    public Task<PagedDto<SupplierDto>?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<SupplierDto>>($"Suppliers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<SupplierDetails?> GetDetailsAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<SupplierDetails>($"Suppliers/{id}", ct);

    public Task<SupplierDto?> CreateAsync(SupplierSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<SupplierSaveRequest, SupplierDto>("Suppliers", req, ct);

    public Task<SupplierDto?> UpdateAsync(Guid id, SupplierSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<SupplierSaveRequest, SupplierDto>($"Suppliers/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Suppliers/{id}", ct);
}
