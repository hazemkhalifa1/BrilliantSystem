using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class UserService(ApiClient api)
{
    public Task<PagedDto<UserDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<UserDto>>($"Users?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<bool> CreateAsync(UserSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<UserSaveRequest, bool>("Users", req, ct);

    public Task<bool> UpdateAsync(Guid id, UserSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<UserSaveRequest, bool>($"Users/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Users/{id}", ct);

    public Task<List<UsersNamesDto>?> GetNamesAsync(CancellationToken ct = default)
        => api.GetAsync<List<UsersNamesDto>>("Users/names", ct);

    public Task ResetPasswordAsync(Guid id, string newPassword, CancellationToken ct = default)
        => api.PostAsync<ResetPasswordRequest, object>($"Users/{id}/reset-password", new ResetPasswordRequest { NewPassword = newPassword }, ct);
}

