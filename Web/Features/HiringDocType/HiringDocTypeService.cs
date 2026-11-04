using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class HiringDocTypeService(ApiClient api)
{
    public Task<HiringDocTypeDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<HiringDocTypeDto>($"HiringDocTypes/{id}", ct);

    public Task<PagedDto<HiringDocTypeDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<PagedDto<HiringDocTypeDto>>($"HiringDocTypes?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<List<HiringDocTypeNameDto>?> GetNamesAsync(CancellationToken ct = default)
        => api.GetAsync<List<HiringDocTypeNameDto>>("HiringDocTypes/names", ct);

    public Task<HiringDocTypeDto?> CreateAsync(HiringDocTypeSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<HiringDocTypeSaveRequest, HiringDocTypeDto>("HiringDocTypes", req, ct);

    public Task<HiringDocTypeDto?> UpdateAsync(Guid id, HiringDocTypeSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<HiringDocTypeSaveRequest, HiringDocTypeDto>($"HiringDocTypes/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"HiringDocTypes/{id}", ct);
}
