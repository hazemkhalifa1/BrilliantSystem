using BrilliantSystem.Web.Models;
using System.Web;

namespace BrilliantSystem.Web.Services;

public class ExitPermitService(ApiClient api)
{
    public Task<PagedDto<ExitPermitDto>?> GetAllAsync(
        string? search = null,
        DateOnly? from = null,
        DateOnly? to = null,
        Guid? employeeId = null,
        int page = 1,
        int pageSize = 20,
        int? employeeType = null,
        CancellationToken ct = default)
    {
        var qs = new List<string> { $"page={page}", $"pageSize={pageSize}" };
        if (!string.IsNullOrWhiteSpace(search))
            qs.Add($"search={HttpUtility.UrlEncode(search)}");
        if (from.HasValue)
            qs.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue)
            qs.Add($"to={to.Value:yyyy-MM-dd}");
        if (employeeId.HasValue)
            qs.Add($"employeeId={employeeId.Value}");
        if (employeeType.HasValue)
            qs.Add($"type={employeeType.Value}");
        var url = $"ExitPermit?{string.Join("&", qs)}";
        return api.GetAsync<PagedDto<ExitPermitDto>>(url, ct);
    }

    public Task<ExitPermitDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<ExitPermitDto>($"ExitPermit/{id}", ct);

    public Task<ExitPermitDto?> CreateAsync(ExitPermitSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<ExitPermitSaveRequest, ExitPermitDto>("ExitPermit", req, ct);

    public Task<bool?> UpdateAsync(Guid id, ExitPermitSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<ExitPermitSaveRequest, bool?>($"ExitPermit/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"ExitPermit/{id}", ct);
}
