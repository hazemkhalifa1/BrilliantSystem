namespace BrilliantSystem.Domain.Entities;

/// <summary>
/// Abstract base class shared by every entity in the system.
/// Provides a stable identity (Guid) plus audit timestamps that are
/// populated automatically by the DbContext on save.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Primary key, generated as a GUID. Values are assigned client-side
    /// so that related entities can be wired together before persisting.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// UTC timestamp of when the entity was first persisted.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// UTC timestamp of the last update, or <c>null</c> if never modified.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
