using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class AccountsService(ApiClient api)
{
    public Task<List<ChartAccountDto>?> GetChartAsync(CancellationToken ct = default)
        => api.GetAsync<List<ChartAccountDto>>("Accounts/chart", ct);

    public Task<byte[]> ExportTrialBalanceAsync(CancellationToken ct = default)
        => api.GetFileAsync("Accounts/chart/export", ct);

    public Task<byte[]> ExportCoaAsync(string? search = null, int type = -1, CancellationToken ct = default)
    {
        var url = "Accounts/chart/coa-export";
        var qs = new List<string>();
        if (!string.IsNullOrWhiteSpace(search)) qs.Add($"search={Uri.EscapeDataString(search)}");
        if (type >= 0) qs.Add($"type={type}");
        if (qs.Count > 0) url += "?" + string.Join("&", qs);
        return api.GetFileAsync(url, ct);
    }

    public Task<List<LeafAccountsDto>?> GetLeafAccountsAsync(CancellationToken ct = default)
        => api.GetAsync<List<LeafAccountsDto>>("Accounts/leafAccounts", ct);

    public async Task<Guid?> CreateAsync(int parentCode, string name, string type, int? level = null, CancellationToken ct = default)
    {
        var body = new Dictionary<string, object>
        {
            ["parentCode"] = parentCode,
            ["name"] = name,
            ["type"] = type,
        };
        if (level is not null) body["level"] = level.Value;
        return await api.PostAsync<Dictionary<string, object>, Guid>("Accounts", body, ct);
    }

    public Task RenameAsync(Guid id, string name, CancellationToken ct = default)
    {
        var body = new Dictionary<string, object> { ["name"] = name };
        return api.PutAsync<Dictionary<string, object>, string>($"Accounts/{id}", body, ct);
    }
}
