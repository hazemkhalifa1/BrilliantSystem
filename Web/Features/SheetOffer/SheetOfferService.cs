using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class SheetOfferService(ApiClient api)
{
    /// <summary>
    /// Sheet offers list, grouped by project: newest revision first, older
    /// revisions nested under it. One page = one page of groups.
    /// </summary>
    public Task<SheetOfferFamilyPageDto?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<SheetOfferFamilyPageDto>($"SheetOffers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    /// <summary>All offers of a code (every revision), newest first — used right after a create.</summary>
    public async Task<IReadOnlyList<SheetOfferListItemDto>> FindByCodeAsync(string code, CancellationToken ct = default)
    {
        var result = await GetPagedAsync(code, 1, 20, ct);

        return (result?.Items ?? new())
            .SelectMany(f => f.Revisions)
            .Where(o => string.Equals(o.Code, code, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(o => o.Date)
            .ToList();
    }

    public Task<SheetOfferDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<SheetOfferDto>($"SheetOffers/{id}", ct);

    /// <summary>Creates the offer and returns the generated code (BE-QI-YY-ProjectNum-Rev00).</summary>
    public Task<string?> CreateAsync(SheetOfferSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<SheetOfferSaveRequest, string>("SheetOffers", req, ct);

    public Task<bool> UpdateAsync(Guid id, SheetOfferSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<SheetOfferSaveRequest, bool>($"SheetOffers/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"SheetOffers/{id}", ct);
}
