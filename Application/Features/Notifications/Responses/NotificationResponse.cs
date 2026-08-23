using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.Notifications.Responses;

/// <summary>
/// Response DTO for a single in-app notification.
/// Manual mapping (no AutoMapper) lives in <see cref="MapToResponse"/>.
/// </summary>
public class NotificationResponse
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public static NotificationResponse MapToResponse(Notification notification) => new()
    {
        Id = notification.Id,
        Title = notification.Title,
        Message = notification.Message,
        IsRead = notification.IsRead,
        CreatedAt = notification.CreatedAt,
    };
}
