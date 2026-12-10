using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class ProductCategoryService(ApiClient api)
{
    public Task<PagedDto<ProductCategoryDto>?> GetAllAsync(
        string? search = null,
        Guid? brandId = null,
        Guid? sectorId = null,
        int page = 1,
        int pageSize = 100,
        CancellationToken ct = default)
        => api.GetAsync<PagedDto<ProductCategoryDto>>($"ProductCategories?{BuildQuery(search, brandId, sectorId, page, pageSize)}", ct);

    /// <summary>
    /// Lightweight Id + Name list (GET api/ProductCategories/names) for dropdowns.
    /// </summary>
    public Task<List<ProductCategoryName>?> GetNamesAsync(Guid? brandId = null, Guid? sectorId = null, CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (brandId.HasValue && brandId.Value != Guid.Empty) qs.Add($"brandId={brandId.Value}");
        if (sectorId.HasValue && sectorId.Value != Guid.Empty) qs.Add($"sectorId={sectorId.Value}");
        var query = qs.Count > 0 ? "?" + string.Join("&", qs) : string.Empty;
        return api.GetAsync<List<ProductCategoryName>>($"ProductCategories/names{query}", ct);
    }

    public Task<ProductCategoryDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<ProductCategoryDto>($"ProductCategories/{id}", ct);

    public Task<bool> CreateAsync(string name, Guid brandId, IEnumerable<Guid>? sectorIds = null, Guid? parentCategoryId = null, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["name"] = name,
            ["brandId"] = brandId,
            ["sectorIds"] = (sectorIds ?? Array.Empty<Guid>()).Where(id => id != Guid.Empty).Distinct().ToList(),
            ["parentCategoryId"] = parentCategoryId
        };
        return api.PostAsync<Dictionary<string, object?>, bool>("ProductCategories", payload, ct);
    }

    public Task<bool> UpdateAsync(Guid id, string name, Guid brandId, IEnumerable<Guid>? sectorIds = null, Guid? parentCategoryId = null, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["name"] = name,
            ["brandId"] = brandId,
            ["sectorIds"] = (sectorIds ?? Array.Empty<Guid>()).Where(id => id != Guid.Empty).Distinct().ToList(),
            ["parentCategoryId"] = parentCategoryId
        };
        return api.PutAsync<Dictionary<string, object?>, bool>($"ProductCategories/{id}", payload, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"ProductCategories/{id}", ct);

    private static string BuildQuery(string? search, Guid? brandId, Guid? sectorId, int page, int pageSize)
    {
        var qs = new List<string> { $"page={page}", $"pageSize={pageSize}" };
        if (!string.IsNullOrWhiteSpace(search)) qs.Add($"search={Uri.EscapeDataString(search.Trim())}");
        if (brandId.HasValue && brandId.Value != Guid.Empty) qs.Add($"brandId={brandId.Value}");
        if (sectorId.HasValue && sectorId.Value != Guid.Empty) qs.Add($"sectorId={sectorId.Value}");
        return string.Join("&", qs);
    }
}
