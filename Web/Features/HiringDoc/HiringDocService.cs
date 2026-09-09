using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class HiringDocService(ApiClient api)
{
    public Task<PagedDto<HiringDocDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 200, CancellationToken ct = default)
        => api.GetAsync<PagedDto<HiringDocDto>>($"HiringDoc?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<HiringDocDto?> CreateAsync(HiringDocSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<HiringDocSaveRequest, HiringDocDto>("HiringDoc", req, ct);

    public Task<HiringDocDto?> UpdateAsync(Guid id, HiringDocSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<HiringDocSaveRequest, HiringDocDto>($"HiringDoc/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"HiringDoc/{id}", ct);
}
