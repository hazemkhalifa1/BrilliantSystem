using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class EmployeeService(ApiClient api)
{
    public async Task<int> GetCountAsync(CancellationToken ct = default)
        => await api.GetAsync<int?>("Employee/count", ct) ?? 0;

    public Task<PagedDto<EmployeeDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, DateOnly? from = null, DateOnly? to = null, CancellationToken ct = default)
    {
        var query = new PagedQuery(search, page, pageSize).ToQueryString();
        if (from.HasValue) query += $"&from={from.Value:yyyy-MM-dd}";
        if (to.HasValue) query += $"&to={to.Value:yyyy-MM-dd}";
        return api.GetAsync<PagedDto<EmployeeDto>>($"Employee?{query}", ct);
    }

    public Task<PagedDto<EmployeeDto>?> GetByDepartmentAsync(Guid departmentId, CancellationToken ct = default)
        => api.GetAsync<PagedDto<EmployeeDto>>($"Employee?departmentId={departmentId}&pageSize=500", ct);

    /// <summary>
    /// Excel export honouring the same search and date filters as the table.
    /// </summary>
    public Task<byte[]> ExportAsync(string? search = null, DateOnly? from = null, DateOnly? to = null, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        var suffix = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return api.GetFileAsync($"Employee/export{suffix}", ct);
    }

    /// <summary>
    /// Excel export of employees still missing hiring docs
    /// (GET api/Employee/missing-docs/export).
    /// </summary>
    public Task<byte[]> ExportMissingDocsAsync(CancellationToken ct = default)
        => api.GetFileAsync("Employee/missing-docs/export", ct);

    /// <summary>
    /// Workforce report: headcount, new hires, leavers, department distribution.
    /// </summary>
    public Task<WorkforceReportDto?> GetWorkforceReportAsync(DateOnly? from = null, DateOnly? to = null, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        var suffix = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return api.GetAsync<WorkforceReportDto>($"Employee/workforce-report{suffix}", ct);
    }

    /// <summary>
    /// Excel export of the workforce report (3 sheets: Workforce, New Hires, Leavers).
    /// </summary>
    public Task<byte[]> ExportWorkforceReportAsync(DateOnly? from = null, DateOnly? to = null, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        var suffix = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return api.GetFileAsync($"Employee/workforce-report/export{suffix}", ct);
    }
    public Task<List<EmployeeNameDto>?> GetNamesAsync(string? departmentName = null, CancellationToken ct = default)
    {
        var query = string.IsNullOrWhiteSpace(departmentName)
            ? "Employee/names"
            : $"Employee/names?departmentName={Uri.EscapeDataString(departmentName)}";
        return api.GetAsync<List<EmployeeNameDto>>(query, ct);
    }

    public Task<EmployeeDto?> GetByIdAsync(Guid id, DateOnly? from = null, DateOnly? to = null, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        var suffix = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return api.GetAsync<EmployeeDto>($"Employee/{id}{suffix}", ct);
    }

    public Task<EmployeeDto?> CreateAsync(EmployeeSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<EmployeeSaveRequest, EmployeeDto>("Employee", req, ct);

    public Task<EmployeeDto?> UpdateAsync(Guid id, EmployeeSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<EmployeeSaveRequest, EmployeeDto>($"Employee/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Employee/{id}", ct);
}
