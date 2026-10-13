namespace BrilliantSystem.Application.Interfaces.Notifications;

public interface INotificationService : IAsyncDisposable
{
    Task SendToUserAsync(Guid userId, string title, string message, CancellationToken ct = default);
    Task SendToRoleAsync(string role, string title, string message, CancellationToken ct = default);
    Task SendToDepartmentAsync(Guid DepartmentId, string title, string message, CancellationToken ct = default);
}
