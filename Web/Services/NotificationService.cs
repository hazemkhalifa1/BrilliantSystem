using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class NotificationService(ApiClient api)
{
    public Task<List<NotificationDto>?> GetAllAsync(int limit = 20, CancellationToken ct = default)
        => api.GetAsync<List<NotificationDto>>($"Notifications?limit={limit}", ct);

    public Task MarkAsReadAsync(Guid notificationId, CancellationToken ct = default)
        => api.PatchAsync<object>($"Notifications/{notificationId}/read", ct);
}
