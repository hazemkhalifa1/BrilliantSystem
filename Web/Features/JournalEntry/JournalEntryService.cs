using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class JournalEntryService(ApiClient api)
{
    public Task<PagedDto<JournalEntryDto>?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<JournalEntryDto>>($"JournalEntries?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<JournalEntryDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<JournalEntryDto>($"JournalEntries/{id}", ct);

    public Task<PagedDto<JournalLineResultDto>?> GetLinesAsync(string? search = null, int page = 1, int pageSize = 50, CancellationToken ct = default)
        => api.GetAsync<PagedDto<JournalLineResultDto>>($"JournalEntries/lines?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<byte[]> ExportAsync(string? search = null, CancellationToken ct = default)
    {
        var url = string.IsNullOrWhiteSpace(search)
            ? "JournalEntries/export"
            : $"JournalEntries/export?search={Uri.EscapeDataString(search)}";
        return api.GetFileAsync(url, ct);
    }

    public Task<bool> CreateAsync(JournalEntrySaveRequest request, CancellationToken ct = default)
        => api.PostAsync<JournalEntrySaveRequest, bool>("JournalEntries", request, ct);

    public Task<bool> UpdateAsync(Guid id, JournalEntrySaveRequest request, CancellationToken ct = default)
        => api.PutAsync<JournalEntrySaveRequest, bool>($"JournalEntries/{id}", request, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"JournalEntries/{id}", ct);
}
