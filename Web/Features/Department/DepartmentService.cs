using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class DepartmentService(ApiClient api)
{
    public Task<PagedDto<DepartmentDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<PagedDto<DepartmentDto>>($"Department?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<DepartmentDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<DepartmentDto>($"Department/{id}", ct);

    public Task<DepartmentDto?> CreateAsync(string name, Guid? managerId = null, CancellationToken ct = default)
        => api.PostAsync<NameManagerRequest, DepartmentDto>("Department", new NameManagerRequest(name, managerId), ct);

    public Task<DepartmentDto?> UpdateAsync(Guid id, string name, Guid? managerId = null, CancellationToken ct = default)
        => api.PutAsync<NameManagerRequest, DepartmentDto>($"Department/{id}", new NameManagerRequest(name, managerId), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Department/{id}", ct);

    private sealed record NameManagerRequest(string Name, Guid? ManagerId);
}
