using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class ProductCategoryService(ApiClient api)
{
    public Task<PagedDto<ProductCategoryDto>?> GetAllAsync(
        string? search = null,
        Guid? brandId = null,
        int page = 1,
        int pageSize = 100,
        CancellationToken ct = default)
        => api.GetAsync<PagedDto<ProductCategoryDto>>($"ProductCategories?{BuildQuery(search, brandId, page, pageSize)}", ct);

    /// <summary>
    /// Lightweight Id + Name list (GET api/ProductCategories/names) for dropdowns.
    /// </summary>
    public Task<List<ProductCategoryName>?> GetNamesAsync(Guid? brandId = null, CancellationToken ct = default)
        => api.GetAsync<List<ProductCategoryName>>(brandId.HasValue && brandId.Value != Guid.Empty
            ? $"ProductCategories/names?brandId={brandId.Value}"
            : "ProductCategories/names", ct);

    public Task<ProductCategoryDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<ProductCategoryDto>($"ProductCategories/{id}", ct);

    public Task<bool> CreateAsync(string name, Guid brandId, Guid? parentCategoryId = null, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object> { ["name"] = name, ["brandId"] = brandId };
        if (parentCategoryId.HasValue) payload["parentCategoryId"] = parentCategoryId.Value;
        return api.PostAsync<Dictionary<string, object>, bool>("ProductCategories", payload, ct);
    }

    public Task<bool> UpdateAsync(Guid id, string name, Guid brandId, Guid? parentCategoryId = null, CancellationToken ct = default)
    {
        var payload = new Dictionary<string, object> { ["name"] = name, ["brandId"] = brandId };
        if (parentCategoryId.HasValue) payload["parentCategoryId"] = parentCategoryId.Value;
        return api.PutAsync<Dictionary<string, object>, bool>($"ProductCategories/{id}", payload, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"ProductCategories/{id}", ct);

    private static string BuildQuery(string? search, Guid? brandId, int page, int pageSize)
    {
        var qs = new List<string> { $"page={page}", $"pageSize={pageSize}" };
        if (!string.IsNullOrWhiteSpace(search)) qs.Add($"search={Uri.EscapeDataString(search.Trim())}");
        if (brandId.HasValue && brandId.Value != Guid.Empty) qs.Add($"brandId={brandId.Value}");
        return string.Join("&", qs);
    }
}
