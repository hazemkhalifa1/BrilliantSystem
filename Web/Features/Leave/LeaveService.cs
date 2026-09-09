using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class LeaveService(ApiClient api)
{
    public Task<PagedDto<LeaveRecordDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<PagedDto<LeaveRecordDto>>($"LeaveRecord?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<LeaveRecordDto?> CreateAsync(LeaveSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<LeaveSaveRequest, LeaveRecordDto>("LeaveRecord", req, ct);

    public Task<LeaveRecordDto?> UpdateAsync(Guid id, LeaveSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<LeaveSaveRequest, LeaveRecordDto>($"LeaveRecord/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"LeaveRecord/{id}", ct);
}
