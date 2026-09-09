using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class BankAccountService(ApiClient api)
{
    public Task<List<BankAccountDto>?> GetAllAsync(Guid? bankId = null, string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (bankId is not null) qs.Add($"bankId={bankId}");
        qs.Add(new PagedQuery(search, page, pageSize).ToQueryString());
        return api.GetAsync<List<BankAccountDto>>($"BankAccounts?{string.Join("&", qs)}", ct);
    }

    public Task<PagedDto<BankAccountDto>?> GetPagedAsync(Guid? bankId = null, string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (bankId is not null) qs.Add($"bankId={bankId}");
        qs.Add(new PagedQuery(search, page, pageSize).ToQueryString());
        return api.GetAsync<PagedDto<BankAccountDto>>($"BankAccounts?{string.Join("&", qs)}", ct);
    }

    public Task<BankAccountDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<BankAccountDto>($"BankAccounts/{id}", ct);

    public Task<BankAccountDto?> CreateAsync(BankAccountSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<BankAccountSaveRequest, BankAccountDto>("BankAccounts", req, ct);

    public Task<BankAccountDto?> UpdateAsync(Guid id, BankAccountSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<BankAccountSaveRequest, BankAccountDto>($"BankAccounts/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"BankAccounts/{id}", ct);
}
