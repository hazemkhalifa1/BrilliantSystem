using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class DepartmentService(ApiClient api)
{
    public Task<PagedDto<DepartmentDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<PagedDto<DepartmentDto>>($"Department?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<DepartmentDto?> CreateAsync(string name, CancellationToken ct = default)
        => api.PostAsync<NameRequest, DepartmentDto>("Department", new NameRequest(name), ct);

    public Task<DepartmentDto?> UpdateAsync(Guid id, string name, CancellationToken ct = default)
        => api.PutAsync<NameRequest, DepartmentDto>($"Department/{id}", new NameRequest(name), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Department/{id}", ct);

    private sealed record NameRequest(string Name);
}
