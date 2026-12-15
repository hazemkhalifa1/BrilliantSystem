using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class ProductService(ApiClient api)
{
    public async Task<int> GetCountAsync(CancellationToken ct = default)
        => await api.GetAsync<int?>("Products/count", ct) ?? 0;

    /// <summary>
    /// Paged product list with search, brand/category/type filters and server-side sorting.
    /// </summary>
    public Task<PagedDto<ProductListItem>?> GetAllAsync(
        string? search = null,
        int page = 1,
        int pageSize = 20,
        Guid? brandId = null,
        Guid? categoryId = null,
        string? productType = null,
        Guid? sectorId = null,
        string? sortBy = null,
        bool sortDescending = false,
        CancellationToken ct = default)
        => api.GetAsync<PagedDto<ProductListItem>>($"Products?{BuildQuery(search, page, pageSize, brandId, categoryId, productType, sortBy, sortDescending, sectorId: sectorId)}", ct);

    /// <summary>
    /// Lightweight Id + Name list (GET api/Products/names) for dropdowns.
    /// Pass 0 for final products only, 1 for spare parts only, or null for everything.
    /// </summary>
    public Task<List<ProductNameDto>?> GetNamesAsync(
        int? productType = null,
        Guid? categoryId = null,
        Guid? sectorId = null,
        CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (productType.HasValue) qs.Add($"productType={productType.Value}");
        if (categoryId.HasValue && categoryId.Value != Guid.Empty) qs.Add($"categoryId={categoryId.Value}");
        if (sectorId.HasValue && sectorId.Value != Guid.Empty) qs.Add($"sectorId={sectorId.Value}");
        var url = qs.Count > 0 ? $"Products/names?{string.Join("&", qs)}" : "Products/names";
        return api.GetAsync<List<ProductNameDto>>(url, ct);
    }

    /// <summary>
    /// Full product (GET api/Products/{id}) — the paged list endpoint no longer
    /// returns Description/ExternalCode (ProductIndexDto), so the edit form
    /// pulls the full row from here.
    /// </summary>
    public Task<ProductListItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<ProductListItem>($"Products/{id}", ct);

    /// <summary>
    /// Product card (GET api/Products/card/{id}) with stock distribution and
    /// transaction log — used by the product details page.
    /// </summary>
    public Task<ProductCard?> GetCardAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<ProductCard>($"Products/card/{id}", ct);

    public Task<bool> CreateAsync(ProductSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<ProductSaveRequest, bool>("Products", req, ct);

    public Task<bool> UpdateAsync(Guid id, ProductSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<ProductSaveRequest, bool>($"Products/{id}", req, ct);

    public Task<byte[]> ExportAsync(Guid id, CancellationToken ct = default)
        => api.GetFileAsync($"Products/{id}/export", ct);

    /// <summary>
    /// Excel export honouring the same filters and sort as the on-screen table.
    /// </summary>
    public Task<byte[]> ExportAllAsync(
        string? search = null,
        Guid? brandId = null,
        string? productType = null,
        string? sortBy = null,
        bool sortDescending = false,
        Guid? sectorId = null,
        CancellationToken ct = default)
        => api.GetFileAsync($"Products/export?{BuildQuery(search, 1, 0, brandId, null, productType, sortBy, sortDescending, includePaging: false, sectorId: sectorId)}", ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Products/{id}", ct);

    private static string BuildQuery(
        string? search,
        int page,
        int pageSize,
        Guid? brandId,
        Guid? categoryId = null,
        string? productType = null,
        string? sortBy = null,
        bool sortDescending = false,
        bool includePaging = true,
        Guid? sectorId = null)
    {
        var qs = new List<string>();
        if (!string.IsNullOrWhiteSpace(search)) qs.Add($"search={Uri.EscapeDataString(search.Trim())}");
        if (brandId.HasValue && brandId.Value != Guid.Empty) qs.Add($"brandId={brandId.Value}");
        if (sectorId.HasValue && sectorId.Value != Guid.Empty) qs.Add($"sectorId={sectorId.Value}");
        if (categoryId.HasValue && categoryId.Value != Guid.Empty)
        {
            qs.Add($"categoryId={categoryId.Value}");
            qs.Add("includeSubCategories=true");
        }
        if (!string.IsNullOrWhiteSpace(productType)) qs.Add($"type={Uri.EscapeDataString(productType)}");
        if (!string.IsNullOrWhiteSpace(sortBy)) qs.Add($"sortBy={Uri.EscapeDataString(sortBy)}");
        if (sortDescending) qs.Add("sortDesc=true");
        if (includePaging)
        {
            qs.Add($"page={page}");
            qs.Add($"pageSize={pageSize}");
        }
        return string.Join("&", qs);
    }
};
