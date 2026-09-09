using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class BankService(ApiClient api)
{
    public Task<List<BankDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 50, CancellationToken ct = default)
        => api.GetAsync<List<BankDto>>($"Banks?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<PagedDto<BankDto>?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<BankDto>>($"Banks?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<BankDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<BankDto>($"Banks/{id}", ct);

    public Task<BankDto?> CreateAsync(string name, CancellationToken ct = default)
        => api.PostAsync<Dictionary<string, object>, BankDto>("Banks", new Dictionary<string, object> { ["name"] = name }, ct);

    public Task<BankDto?> UpdateAsync(Guid id, string name, CancellationToken ct = default)
        => api.PutAsync<Dictionary<string, object>, BankDto>($"Banks/{id}", new Dictionary<string, object> { ["name"] = name }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Banks/{id}", ct);
}
