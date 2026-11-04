using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class RoleService(ApiClient api)
{
    public Task<List<RoleDto>?> GetAllAsync(string? search = null, CancellationToken ct = default)
    {
        var qs = string.IsNullOrWhiteSpace(search) ? "" : $"?search={Uri.EscapeDataString(search.Trim())}";
        return api.GetAsync<List<RoleDto>>($"Roles{qs}", ct);
    }

    public Task<RoleDetailsDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<RoleDetailsDto>($"Roles/{id}", ct);

    public Task<List<RoleNamesDto>?> GetNamesAsync(CancellationToken ct = default)
        => api.GetAsync<List<RoleNamesDto>>("Roles/names", ct);

    public Task<bool> CreateAsync(RoleSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<RoleSaveRequest, bool>("Roles", req, ct);

    public Task<bool> UpdateAsync(Guid id, RoleSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<RoleSaveRequest, bool>($"Roles/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Roles/{id}", ct);

    public Task<List<PermissionGroupDto>?> GetPermissionGroupsAsync(CancellationToken ct = default)
        => api.GetAsync<List<PermissionGroupDto>>("Permissions", ct);
}