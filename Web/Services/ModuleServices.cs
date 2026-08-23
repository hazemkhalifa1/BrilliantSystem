using BrilliantSystem.Web.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BrilliantSystem.Web.Services;

public record PagedQuery(string? Search, int Page, int PageSize)
{
    public string ToQueryString()
    {
        var qs = new List<string>();
        if (!string.IsNullOrWhiteSpace(Search)) qs.Add($"search={Uri.EscapeDataString(Search)}");
        qs.Add($"page={Page}");
        qs.Add($"pageSize={PageSize}");
        return string.Join("&", qs);
    }
}

public class BrandService(ApiClient api)
{
    public Task<List<BrandDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<List<BrandDto>>($"Brand?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<BrandDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<BrandDto>($"Brand/{id}", ct);

    public Task<BrandDto?> CreateAsync(string name, CancellationToken ct = default)
        => api.PostAsync<Dictionary<string, object>, BrandDto>("Brand", new Dictionary<string, object> { ["name"] = name }, ct);

    public Task<BrandDto?> UpdateAsync(Guid id, string name, CancellationToken ct = default)
        => api.PutAsync<Dictionary<string, object>, BrandDto>($"Brand/{id}", new Dictionary<string, object> { ["name"] = name }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Brand/{id}", ct);
}

public class ProductService(ApiClient api)
{
    public Task<List<ProductListItem>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<List<ProductListItem>>($"Products?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<ProductCard?> GetCardAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<ProductCard>($"Products/{id}", ct);

    public Task<ProductListItem?> CreateAsync(ProductSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<ProductSaveRequest, ProductListItem>("Products", req, ct);

    public Task<ProductListItem?> UpdateAsync(Guid id, ProductSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<ProductSaveRequest, ProductListItem>($"Products/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Products/{id}", ct);
}

public class WarehouseService(ApiClient api)
{
    public Task<List<WarehouseDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<List<WarehouseDto>>($"Warehouses?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<WarehouseDetails?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<WarehouseDetails>($"Warehouses/{id}", ct);

    public Task<WarehouseDetails?> CreateAsync(WarehouseCreateRequest req, CancellationToken ct = default)
        => api.PostAsync<WarehouseCreateRequest, WarehouseDetails>("Warehouses", req, ct);

    public Task<WarehouseDetails?> UpdateAsync(Guid id, WarehouseUpdateRequest req, CancellationToken ct = default)
        => api.PutAsync<WarehouseUpdateRequest, WarehouseDetails>($"Warehouses/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Warehouses/{id}", ct);
}

public class StockService(ApiClient api)
{
    public Task<List<StockRow>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 50, CancellationToken ct = default)
        => api.GetAsync<List<StockRow>>($"ProductWarehouses?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<StockRow?> CreateAsync(StockSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<StockSaveRequest, StockRow>("ProductWarehouses", req, ct);

    public Task<StockRow?> UpdateAsync(Guid id, StockSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<StockSaveRequest, StockRow>($"ProductWarehouses/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"ProductWarehouses/{id}", ct);
}

public class DepartmentService(ApiClient api)
{
    public Task<List<DepartmentDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<List<DepartmentDto>>($"Department?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<DepartmentDto?> CreateAsync(string name, CancellationToken ct = default)
        => api.PostAsync<NameRequest, DepartmentDto>("Department", new NameRequest(name), ct);

    public Task<DepartmentDto?> UpdateAsync(Guid id, string name, CancellationToken ct = default)
        => api.PutAsync<NameRequest, DepartmentDto>($"Department/{id}", new NameRequest(name), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Department/{id}", ct);

    private sealed record NameRequest(string Name);
}

public class EmployeeService(ApiClient api)
{
    public Task<List<EmployeeDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<List<EmployeeDto>>($"Employee?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<EmployeeDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<EmployeeDto>($"Employee/{id}", ct);

    public Task<EmployeeDto?> CreateAsync(EmployeeSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<EmployeeSaveRequest, EmployeeDto>("Employee", req, ct);

    public Task<EmployeeDto?> UpdateAsync(Guid id, EmployeeSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<EmployeeSaveRequest, EmployeeDto>($"Employee/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Employee/{id}", ct);
}

public class HiringDocTypeService(ApiClient api)
{
    public Task<List<HiringDocTypeDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<List<HiringDocTypeDto>>($"HiringDocTypes?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<HiringDocTypeDto?> CreateAsync(HiringDocTypeSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<HiringDocTypeSaveRequest, HiringDocTypeDto>("HiringDocTypes", req, ct);

    public Task<HiringDocTypeDto?> UpdateAsync(Guid id, HiringDocTypeSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<HiringDocTypeSaveRequest, HiringDocTypeDto>($"HiringDocTypes/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"HiringDocTypes/{id}", ct);
}

public class HiringDocService(ApiClient api)
{
    public Task<List<HiringDocDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 200, CancellationToken ct = default)
        => api.GetAsync<List<HiringDocDto>>($"HiringDoc?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<HiringDocDto?> CreateAsync(HiringDocSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<HiringDocSaveRequest, HiringDocDto>("HiringDoc", req, ct);

    public Task<HiringDocDto?> UpdateAsync(Guid id, HiringDocSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<HiringDocSaveRequest, HiringDocDto>($"HiringDoc/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"HiringDoc/{id}", ct);
}

public class EmployeeDocService(ApiClient api)
{
    public Task<List<EmployeeHiringDocDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<List<EmployeeHiringDocDto>>($"EmployeeHiringDocs?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public async Task<EmployeeHiringDocDto?> UploadAsync(Guid employeeId, Guid hiringDocId, IBrowserFile file, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent
        {
            { new StringContent(employeeId.ToString()), "employeeId" },
            { new StringContent(hiringDocId.ToString()), "hiringDocId" },
            {
                new StreamContent(file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024)),
                "file", file.Name
            }
        };
        return await api.PostMultipartAsync<EmployeeHiringDocDto>("EmployeeHiringDocs", content, ct);
    }
}

public class LeaveService(ApiClient api)
{
    public Task<List<LeaveRecordDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<List<LeaveRecordDto>>($"LeaveRecord?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<LeaveRecordDto?> CreateAsync(LeaveSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<LeaveSaveRequest, LeaveRecordDto>("LeaveRecord", req, ct);

    public Task<LeaveRecordDto?> UpdateAsync(Guid id, LeaveSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<LeaveSaveRequest, LeaveRecordDto>($"LeaveRecord/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"LeaveRecord/{id}", ct);
}

public class BomService(ApiClient api)
{
    public Task<List<BomListDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 50, CancellationToken ct = default)
        => api.GetAsync<List<BomListDto>>($"BOMList?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<BomListDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<BomListDto>($"BOMList/{id}", ct);

    public Task<BomListDto?> CreateAsync(BomSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<BomSaveRequest, BomListDto>("BOMList", req, ct);

    public Task<BomListDto?> UpdateAsync(Guid id, BomSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<BomSaveRequest, BomListDto>($"BOMList/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"BOMList/{id}", ct);
}
