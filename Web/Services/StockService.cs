using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class StockService(ApiClient api)
{
    public Task<PagedDto<StockRow>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 50, CancellationToken ct = default)
        => api.GetAsync<PagedDto<StockRow>>($"ProductWarehouses?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<StockRow?> CreateAsync(StockSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<StockSaveRequest, StockRow>("ProductWarehouses", req, ct);

    public Task<StockRow?> UpdateAsync(Guid id, StockSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<StockSaveRequest, StockRow>($"ProductWarehouses/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"ProductWarehouses/{id}", ct);
}
