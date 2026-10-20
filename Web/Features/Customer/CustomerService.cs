using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class CustomerService(ApiClient api)
{
    public Task<List<CustomerDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<List<CustomerDto>>($"Customers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<PagedDto<CustomerDto>?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<CustomerDto>>($"Customers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<CustomerDetailsDto?> GetDetailsAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<CustomerDetailsDto>($"Customers/{id}", ct);

    /// <summary>
    /// Lightweight Id + Name list (GET api/Customers/names) for dropdowns.
    /// Route: GET api/Customers/names -> CustomersController.GetNames
    /// </summary>
    public Task<List<CustomerNameDto>?> GetNamesAsync(CancellationToken ct = default)
        => api.GetAsync<List<CustomerNameDto>>("Customers/names", ct);

    public Task<CustomerDto?> CreateAsync(CustomerSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<CustomerSaveRequest, CustomerDto>("Customers", req, ct);

    public Task<CustomerDto?> UpdateAsync(Guid id, CustomerSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<CustomerSaveRequest, CustomerDto>($"Customers/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Customers/{id}", ct);
}
