namespace BrilliantSystem.Domain.Entities;

/// <summary>
/// An in-app notification persisted in the database and shown to the
/// owning user. Note: the spec's entity used <c>string</c> for the FK,
/// but because <see cref="ApplicationUser"/> keys are <see cref="Guid"/>,
/// <see cref="UserId"/> is typed <c>Guid?</c> so EF Core can create a real
/// foreign-key relationship.
/// </summary>
public class Notification : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; } = false;

    /// <summary>Owning user (nullable because a notification may be system-wide).</summary>
    public Guid? UserId { get; set; }

    public ApplicationUser? User { get; set; }
}
