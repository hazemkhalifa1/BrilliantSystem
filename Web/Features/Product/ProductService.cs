using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class ProductService(ApiClient api)
{
    public async Task<int> GetCountAsync(CancellationToken ct = default)
        => await api.GetAsync<int?>("Products/count", ct) ?? 0;

    public Task<PagedDto<ProductListItem>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<ProductListItem>>($"Products?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    /// <summary>
    /// Lightweight Id + Name list (GET api/Products/names) for dropdowns.
    /// </summary>
    public Task<List<ProductNameDto>?> GetNamesAsync(CancellationToken ct = default)
        => api.GetAsync<List<ProductNameDto>>("Products/names", ct);

    public Task<ProductCard?> GetCardAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<ProductCard>($"Products/{id}", ct);

    public Task<ProductListItem?> CreateAsync(ProductSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<ProductSaveRequest, ProductListItem>("Products", req, ct);

    public Task<ProductListItem?> UpdateAsync(Guid id, ProductSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<ProductSaveRequest, ProductListItem>($"Products/{id}", req, ct);

    public Task<byte[]> ExportAsync(Guid id, CancellationToken ct = default)
        => api.GetFileAsync($"Products/{id}/export", ct);

    public Task<byte[]> ExportAllAsync(string? search = null, CancellationToken ct = default)
    {
        var url = string.IsNullOrWhiteSpace(search)
            ? "Products/export"
            : $"Products/export?search={Uri.EscapeDataString(search)}";
        return api.GetFileAsync(url, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Products/{id}", ct);
};
