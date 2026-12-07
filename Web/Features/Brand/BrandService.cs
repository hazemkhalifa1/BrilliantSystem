using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class BrandService(ApiClient api)
{
    public Task<PagedDto<BrandDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<PagedDto<BrandDto>>($"Brand?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<BrandDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<BrandDto>($"Brand/{id}", ct);

    public Task<bool> CreateAsync(string name, Guid sectorId, CancellationToken ct = default)
        => api.PostAsync<Dictionary<string, object>, bool>("Brand", new Dictionary<string, object> { ["name"] = name, ["sectorId"] = sectorId }, ct);

    public Task<bool> UpdateAsync(Guid id, string name, Guid sectorId, CancellationToken ct = default)
        => api.PutAsync<Dictionary<string, object>, bool>($"Brand/{id}", new Dictionary<string, object> { ["name"] = name, ["sectorId"] = sectorId }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Brand/{id}", ct);
}
