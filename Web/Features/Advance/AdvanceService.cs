using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class AdvanceService(ApiClient api, CashService cashService)
{
    public Task<List<AdvanceDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var url = $"Advances?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(search)) url += $"&search={Uri.EscapeDataString(search)}";
        return api.GetAsync<List<AdvanceDto>>(url, ct);
    }

    public Task<AdvanceDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<AdvanceDto>($"Advances/{id}", ct);

    public Task<byte[]> ExportAsync(string? search = null, CancellationToken ct = default)
    {
        var url = "Advances/export";
        if (!string.IsNullOrWhiteSpace(search)) url += $"?search={Uri.EscapeDataString(search)}";
        return api.GetFileAsync(url, ct);
    }

    public Task<bool> CreateAsync(AdvanceSaveRequest request, CancellationToken ct = default)
        => api.PostAsync<AdvanceSaveRequest, bool>("Advances", request, ct);

    public Task<bool> UpdateAsync(Guid id, AdvanceSaveRequest request, CancellationToken ct = default)
        => api.PutAsync<AdvanceSaveRequest, bool>($"Advances/{id}", request, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Advances/{id}", ct);

    public Task<bool> CompleteAsync(Guid id, CompleteAdvanceRequest request, CancellationToken ct = default)
        => api.PostAsync<CompleteAdvanceRequest, bool>($"Advances/{id}/complete", request, ct);

    public List<CashDto>? Cashes = null;

    public async Task EnsureCashesAsync(CancellationToken ct = default)
    {
        if (Cashes is not null) return;
        Cashes = await cashService.GetAllAsync(pageSize: 200, ct: ct) ?? new();
    }
}
