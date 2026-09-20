using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

/// <summary>
/// Self-service API calls for the Employee Portal. Every call hits the
/// Portal controller, which reads the employee id from the JWT claims,
/// so an employee can only ever see their own data.
/// </summary>
public class PortalService(ApiClient api)
{
    public Task<EmployeeDto?> GetMyProfileAsync(CancellationToken ct = default)
        => api.GetAsync<EmployeeDto>("Portal/employee", ct);

    public Task<PagedDto<LeaveRecordDto>?> GetMyLeavesAsync(int pageSize = 500, CancellationToken ct = default)
        => api.GetAsync<PagedDto<LeaveRecordDto>>($"Portal/leaves?pageSize={pageSize}", ct);

    public Task<HiringDocTypeDto?> GetMyDocTypeAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<HiringDocTypeDto>($"Portal/doc-types/{id}", ct);

    public Task<PagedDto<EmployeeHiringDocDto>?> GetMyDocsAsync(CancellationToken ct = default)
        => api.GetAsync<PagedDto<EmployeeHiringDocDto>>("Portal/docs?pageSize=100", ct);

    public Task<byte[]> GetMyDocFileAsync(Guid id, CancellationToken ct = default)
        => api.GetFileAsync($"Portal/docs/{id}/file", ct);

    public Task<bool> CreateLeaveRequestAsync(CreateLeaveRequestDto payload, CancellationToken ct = default)
        => api.PostAsync<CreateLeaveRequestDto, bool>("LeaveRequest/create", payload, ct);

    public Task<bool> CancelLeaveRequestAsync(CancelLeaveRequestDto payload, CancellationToken ct = default)
        => api.PostAsync<CancelLeaveRequestDto, bool>("LeaveRequest/cancel", payload, ct);
}