using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class BankService(ApiClient api)
{
    public Task<List<BankDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 50, CancellationToken ct = default)
        => api.GetAsync<List<BankDto>>($"Banks?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<PagedDto<BankDto>?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<BankDto>>($"Banks?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<BankDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<BankDto>($"Banks/{id}", ct);

    public Task<BankDto?> CreateAsync(string name, CancellationToken ct = default)
        => api.PostAsync<Dictionary<string, object>, BankDto>("Banks", new Dictionary<string, object> { ["name"] = name }, ct);

    public Task<BankDto?> UpdateAsync(Guid id, string name, CancellationToken ct = default)
        => api.PutAsync<Dictionary<string, object>, BankDto>($"Banks/{id}", new Dictionary<string, object> { ["name"] = name }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Banks/{id}", ct);
}

public class BankAccountService(ApiClient api)
{
    public Task<List<BankAccountDto>?> GetAllAsync(Guid? bankId = null, string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (bankId is not null) qs.Add($"bankId={bankId}");
        qs.Add(new PagedQuery(search, page, pageSize).ToQueryString());
        return api.GetAsync<List<BankAccountDto>>($"BankAccounts?{string.Join("&", qs)}", ct);
    }

    public Task<PagedDto<BankAccountDto>?> GetPagedAsync(Guid? bankId = null, string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (bankId is not null) qs.Add($"bankId={bankId}");
        qs.Add(new PagedQuery(search, page, pageSize).ToQueryString());
        return api.GetAsync<PagedDto<BankAccountDto>>($"BankAccounts?{string.Join("&", qs)}", ct);
    }

    public Task<BankAccountDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<BankAccountDto>($"BankAccounts/{id}", ct);

    public Task<BankAccountDto?> CreateAsync(BankAccountSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<BankAccountSaveRequest, BankAccountDto>("BankAccounts", req, ct);

    public Task<BankAccountDto?> UpdateAsync(Guid id, BankAccountSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<BankAccountSaveRequest, BankAccountDto>($"BankAccounts/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"BankAccounts/{id}", ct);
}

public class CustomerService(ApiClient api)
{
    public Task<List<CustomerDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<List<CustomerDto>>($"Customers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<PagedDto<CustomerDto>?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<CustomerDto>>($"Customers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<CustomerDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<CustomerDto>($"Customers/{id}", ct);

    public Task<CustomerDto?> CreateAsync(CustomerSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<CustomerSaveRequest, CustomerDto>("Customers", req, ct);

    public Task<CustomerDto?> UpdateAsync(Guid id, CustomerSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<CustomerSaveRequest, CustomerDto>($"Customers/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Customers/{id}", ct);
}

public class SupplierService(ApiClient api)
{
    public Task<List<SupplierDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<List<SupplierDto>>($"Suppliers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<PagedDto<SupplierDto>?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<SupplierDto>>($"Suppliers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<SupplierDetails?> GetDetailsAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<SupplierDetails>($"Suppliers/{id}", ct);

    public Task<SupplierDto?> CreateAsync(SupplierSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<SupplierSaveRequest, SupplierDto>("Suppliers", req, ct);

    public Task<SupplierDto?> UpdateAsync(Guid id, SupplierSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<SupplierSaveRequest, SupplierDto>($"Suppliers/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Suppliers/{id}", ct);
}

public class AccountsService(ApiClient api)
{
    public Task<List<ChartAccountDto>?> GetChartAsync(CancellationToken ct = default)
        => api.GetAsync<List<ChartAccountDto>>("Accounts/chart", ct);

    public async Task<Guid?> CreateAsync(int parentCode, string name, string type, int? level = null, CancellationToken ct = default)
    {
        var body = new Dictionary<string, object>
        {
            ["parentCode"] = parentCode,
            ["name"] = name,
            ["type"] = type,
        };
        if (level is not null) body["level"] = level.Value;
        return await api.PostAsync<Dictionary<string, object>, Guid>("Accounts", body, ct);
    }

    public Task RenameAsync(Guid id, string name, CancellationToken ct = default)
    {
        var body = new Dictionary<string, object> { ["name"] = name };
        return api.PutAsync<Dictionary<string, object>, string>($"Accounts/{id}", body, ct);
    }
}
