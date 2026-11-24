using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class SalesDataService(ApiClient api)
{
    public Task<PagedDto<SalesDataDto>?> GetAllAsync(
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
        => api.GetAsync<PagedDto<SalesDataDto>>(
            $"SalesData?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<SalesDataDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<SalesDataDto>($"SalesData/{id}", ct);

    public Task<bool?> CreateAsync(SalesDataSaveRequest request, CancellationToken ct = default)
        => api.PostAsync<SalesDataSaveRequest, bool?>("SalesData", request, ct);

    public Task<bool?> UpdateAsync(Guid id, SalesDataSaveRequest request, CancellationToken ct = default)
        => api.PutAsync<SalesDataSaveRequest, bool?>($"SalesData/{id}", request, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"SalesData/{id}", ct);
}
