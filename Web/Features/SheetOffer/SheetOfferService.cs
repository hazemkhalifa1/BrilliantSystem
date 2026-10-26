using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class SheetOfferService(ApiClient api)
{
    public Task<PagedDto<SheetOfferDto>?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<SheetOfferDto>>($"SheetOffers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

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
