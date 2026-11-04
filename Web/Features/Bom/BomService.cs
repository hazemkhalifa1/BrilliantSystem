using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class BomService(ApiClient api)
{
    public Task<PagedDto<BomListDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 50, CancellationToken ct = default)
        => api.GetAsync<PagedDto<BomListDto>>($"BOMList?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<BomListDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<BomListDto>($"BOMList/{id}", ct);

    public Task<BomListDto?> CreateAsync(BomSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<BomSaveRequest, BomListDto>("BOMList", req, ct);

    public Task<List<BomListNames>?> GetNamesAsync(CancellationToken ct = default)
        => api.GetAsync<List<BomListNames>>($"BOMList/name/", ct);

    public Task<BomListDto?> UpdateAsync(Guid id, BomSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<BomSaveRequest, BomListDto>($"BOMList/{id}", req, ct);
    public async Task<int> GetCountAsync(CancellationToken ct = default)
    => await api.GetAsync<int?>("BOMList/count", ct) ?? 0;

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"BOMList/{id}", ct);
}
