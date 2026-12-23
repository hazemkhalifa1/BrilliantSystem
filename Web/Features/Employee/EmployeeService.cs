using BrilliantSystem.Web.Features.Employee;
using BrilliantSystem.Web.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BrilliantSystem.Web.Services;

public class EmployeeService(ApiClient api)
{
    public async Task<int> GetCountAsync(int? type = null, CancellationToken ct = default)
        => await api.GetAsync<int?>(type != null ? $"Employee/count?type={type}" : "Employee/count", ct) ?? 0;

    public Task<PagedDto<EmployeeDto>?> GetAllAsync(int? employeeType, string? search = null, int page = 1, int pageSize = 20, DateOnly? from = null, DateOnly? to = null, string? status = null, Guid? departmentId = null, string? sortBy = null, bool sortDescending = false, bool? documentStatus = null, CancellationToken ct = default)
    {
        var query = new PagedQuery(search, page, pageSize).ToQueryString();
        if (employeeType.HasValue) query += $"&type={employeeType}";
        if (from.HasValue) query += $"&from={from.Value:yyyy-MM-dd}";
        if (to.HasValue) query += $"&to={to.Value:yyyy-MM-dd}";
        if (!string.IsNullOrWhiteSpace(status)) query += $"&status={Uri.EscapeDataString(status)}";
        if (departmentId.HasValue && departmentId.Value != Guid.Empty) query += $"&departmentId={departmentId.Value}";
        if (documentStatus.HasValue) query += $"&documentStatus={(documentStatus.Value ? "true" : "false")}";
        if (!string.IsNullOrWhiteSpace(sortBy)) query += $"&sortBy={Uri.EscapeDataString(sortBy)}";
        if (sortDescending) query += "&sortDescending=true";
        return api.GetAsync<PagedDto<EmployeeDto>>($"Employee?{query}", ct);
    }

    /// <summary>
    /// Excel export honouring the same search and date filters as the table.
    /// </summary>
    public Task<byte[]> ExportAttendanceAsync(string? search = null, int? employeeType = null, DateOnly? from = null, DateOnly? to = null, Guid? departmentId = null, string? status = null, bool? documentStatus = null, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (employeeType.HasValue) query.Add($"employeeType={employeeType}");
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
        if (departmentId.HasValue && departmentId.Value != Guid.Empty) query.Add($"departmentId={departmentId.Value}");
        if (!string.IsNullOrWhiteSpace(status)) query.Add($"status={Uri.EscapeDataString(status)}");
        if (documentStatus.HasValue) query.Add($"documentStatus={(documentStatus.Value ? "true" : "false")}");
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        var suffix = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return api.GetFileAsync($"Employee/attendance/export{suffix}", ct);
    }
    public Task<byte[]> ExportInfoAsync(string? search = null, DateOnly? from = null, DateOnly? to = null, Guid? departmentId = null, string? status = null, bool? documentStatus = null, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
        if (departmentId.HasValue && departmentId.Value != Guid.Empty) query.Add($"departmentId={departmentId.Value}");
        if (!string.IsNullOrWhiteSpace(status)) query.Add($"status={Uri.EscapeDataString(status)}");
        if (documentStatus.HasValue) query.Add($"documentStatus={(documentStatus.Value ? "true" : "false")}");
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        var suffix = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return api.GetFileAsync($"Employee/info/export{suffix}", ct);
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
    public Task<WorkforceReportDto?> GetWorkforceReportAsync(DateOnly? from = null, DateOnly? to = null, int? status = null, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        if (status.HasValue) query.Add($"status={status}");
        var suffix = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return api.GetAsync<WorkforceReportDto>($"Employee/workforce-report{suffix}", ct);
    }

    /// <summary>
    /// Excel export of the workforce report (3 sheets: Workforce, New Hires, Leavers).
    /// </summary>
    public Task<byte[]> ExportWorkforceReportAsync(DateOnly? from = null, DateOnly? to = null, int? status = null, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        if (status.HasValue) query.Add($"status={status}");
        var suffix = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return api.GetFileAsync($"Employee/workforce-report/export{suffix}", ct);
    }
    public Task<List<EmployeeNameDto>?> GetNamesAsync(string? departmentName = null, int? employeeType = null, CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (!string.IsNullOrWhiteSpace(departmentName)) qs.Add($"departmentName={Uri.EscapeDataString(departmentName)}");
        if (employeeType.HasValue) qs.Add($"type={employeeType.Value}");
        var query = qs.Count > 0 ? $"Employee/names?{string.Join("&", qs)}" : "Employee/names";
        return api.GetAsync<List<EmployeeNameDto>>(query, ct);
    }

    public Task<EmployeeProfileDto?> GetByIdAsync(Guid id, DateOnly? from = null, DateOnly? to = null, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        var suffix = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return api.GetAsync<EmployeeProfileDto>($"Employee/{id}{suffix}", ct);
    }

    /// <summary>
    /// Excel export of the employee details page (info, leaves, exit permits
    /// and daily logs) honouring the period filter.
    /// </summary>
    public Task<byte[]> ExportDetailsAsync(Guid id, DateOnly? from = null, DateOnly? to = null, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        var suffix = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return api.GetFileAsync($"Employee/{id}/export{suffix}", ct);
    }

    public Task<bool> CreateAsync(EmployeeSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<EmployeeSaveRequest, bool>("Employee", req, ct);

    public Task<bool> UpdateAsync(Guid id, EmployeeSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<EmployeeSaveRequest, bool>($"Employee/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Employee/{id}", ct);

    // ==================== Employee file lists (Custodies / Permissions / Warning) ====================

    public async Task<bool> UploadFileAsync(Guid employeeId, string field, IBrowserFile file, CancellationToken ct = default)
    {
        var buffer = new MemoryStream();
        await using (var stream = file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024))
            await stream.CopyToAsync(buffer, ct);
        buffer.Position = 0;

        using var content = new MultipartFormDataContent
        {
            { new StringContent(field), "field" },
            { new StreamContent(buffer), "file", file.Name }
        };
        return await api.PostMultipartAsync<bool>(HttpMethod.Post, $"Employee/{employeeId}/files", content, ct, tag: $"empfile:{employeeId}:{field}:{file.Name}");
    }

    public Task<bool> DeleteFileAsync(Guid employeeId, string field, int index, CancellationToken ct = default)
        => api.DeleteAsync<bool>($"Employee/{employeeId}/files/{index}?field={field}", ct);

    public Task<byte[]> GetFileAsync(Guid employeeId, string field, int index, CancellationToken ct = default)
        => api.GetFileAsync($"Employee/{employeeId}/files/{index}?field={field}", ct);
}
