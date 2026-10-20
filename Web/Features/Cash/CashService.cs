using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class CashService(ApiClient api)
{
    public Task<List<CashDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var url = $"Cash?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(search)) url += $"&search={Uri.EscapeDataString(search)}";
        return api.GetAsync<List<CashDto>>(url, ct);
    }

    public Task<CashDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<CashDto>($"Cash/{id}", ct);

    public Task<byte[]> ExportAsync(Guid id, CancellationToken ct = default)
        => api.GetFileAsync($"Cash/{id}/export", ct);

    public Task<bool> CreateAsync(CashSaveRequest request, CancellationToken ct = default)
        => api.PostAsync<CashSaveRequest, bool>("Cash", request, ct);

    public Task<bool> AddTransactionAsync(Guid id, CashTransactionSaveRequest request, CancellationToken ct = default)
        => api.PostAsync<CashTransactionSaveRequest, bool>($"Cash/{id}/transactions", request, ct);

    public Task<bool> UpdateAsync(Guid id, CashSaveRequest request, CancellationToken ct = default)
        => api.PutAsync<CashSaveRequest, bool>($"Cash/{id}", request, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Cash/{id}", ct);
}
