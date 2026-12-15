using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class SectorService(ApiClient api)
{
    public Task<PagedDto<SectorDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<PagedDto<SectorDto>>($"Sectors?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    /// <summary>Lightweight hierarchical Id + Name list for dropdowns.</summary>
    public Task<List<SectorNameDto>?> GetNamesAsync(string? search = null, CancellationToken ct = default)
        => api.GetAsync<List<SectorNameDto>>(string.IsNullOrWhiteSpace(search) ? "Sectors/names" : $"Sectors/names?search={Uri.EscapeDataString(search.Trim())}", ct);

    public Task<SectorDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<SectorDto>($"Sectors/{id}", ct);

    public Task<bool> CreateAsync(string name, Guid? parentSectorId = null, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?> { ["name"] = name, ["parentSectorId"] = parentSectorId };
        return api.PostAsync<Dictionary<string, object?>, bool>("Sectors", payload, ct);
    }

    public Task<bool> UpdateAsync(Guid id, string name, Guid? parentSectorId = null, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?> { ["name"] = name, ["parentSectorId"] = parentSectorId };
        return api.PutAsync<Dictionary<string, object?>, bool>($"Sectors/{id}", payload, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Sectors/{id}", ct);
}
