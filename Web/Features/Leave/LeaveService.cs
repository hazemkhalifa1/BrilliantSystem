using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class LeaveService(ApiClient api)
{
    public Task<PagedDto<LeaveRecordDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, int? employeeType = null, CancellationToken ct = default)
    {
        var query = new PagedQuery(search, page, pageSize).ToQueryString();
        if (employeeType.HasValue) query += $"&type={employeeType.Value}";
        return api.GetAsync<PagedDto<LeaveRecordDto>>($"LeaveRecord?{query}", ct);
    }


    public Task<bool?> CreateAsync(LeaveSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<LeaveSaveRequest, bool?>("LeaveRecord", req, ct);

    public Task<bool?> UpdateAsync(Guid id, LeaveSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<LeaveSaveRequest, bool?>($"LeaveRecord/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"LeaveRecord/{id}", ct);
}
