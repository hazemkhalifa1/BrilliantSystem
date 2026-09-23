using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class RequestCountDto
{
    public int TotalRequest { get; set; }
    public int TotalWaitingRequest { get; set; }
}

public class RequestService(ApiClient api)
{
    public Task<RequestCountDto?> GetCountAsync(CancellationToken ct = default)
        => api.GetAsync<RequestCountDto>("Request/count", ct);

    public Task<PagedDto<RequestDto>?> GetAllAsync(string? search = null, int? requestType = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var qs = new PagedQuery(search, page, pageSize).ToQueryString();
        if (requestType.HasValue)
            qs += $"&requestType={requestType.Value}";
        return api.GetAsync<PagedDto<RequestDto>>($"Request?{qs}", ct);
    }

    public Task<RequestDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<RequestDto>($"Request/{id}", ct);

    /// <summary>
    /// Type-specific endpoint: fetch the composite LeaveRecord + Request.
    /// Route: GET api/LeaveRequest/{requestId} -> LeaveRequestController.GetByRequestId
    /// </summary>
    public Task<LeaveRecordRequestDetailsDto?> GetLeaveRequestAsync(Guid requestId, CancellationToken ct = default)
        => api.GetAsync<LeaveRecordRequestDetailsDto>($"LeaveRequest/{requestId}", ct);

    public async Task<bool> AcceptAsync(Guid id, CancellationToken ct = default)
    {
        var res = await api.PostAsync<object, bool>($"Request/{id}/accept", new { }, ct);
        return res;
    }

    public async Task<bool> RejectAsync(Guid id, CancellationToken ct = default)
    {
        var res = await api.PostAsync<object, bool>($"Request/{id}/reject", new { }, ct);
        return res;
    }

}
