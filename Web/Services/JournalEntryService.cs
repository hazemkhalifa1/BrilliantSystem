using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class JournalEntryService(ApiClient api)
{
    public Task<PagedDto<JournalEntryDto>?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<JournalEntryDto>>($"JournalEntries?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<JournalEntryDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<JournalEntryDto>($"JournalEntries/{id}", ct);

    public Task<bool> CreateAsync(JournalEntrySaveRequest request, CancellationToken ct = default)
        => api.PostAsync<JournalEntrySaveRequest, bool>("JournalEntries", request, ct);
}
