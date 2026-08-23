namespace BrilliantSystem.Domain.Entities;

/// <summary>
/// A long-lived refresh token that is persisted in the database and used
/// to obtain a new short-lived access token when the current one expires.
/// Tokens are rotated on every refresh: the old one is revoked and a new
/// one issued, so a stolen token can only be used once.
/// </summary>
public class RefreshToken : BaseEntity
{
    /// <summary>Owner of the token (FK to <see cref="ApplicationUser.Id"/>).</summary>
    public Guid UserId { get; set; }

    public ApplicationUser? User { get; set; }

    /// <summary>The opaque token value sent to the client.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>UTC expiry of this token.</summary>
    public DateTime ExpiresAtUtc { get; set; }

    /// <summary>IP address the token was originally issued for.</summary>
    public string CreatedByIp { get; set; } = string.Empty;

    /// <summary>UTC timestamp of when the token was revoked, if any.</summary>
    public DateTime? RevokedAtUtc { get; set; }

    /// <summary>IP address that revoked the token, if any.</summary>
    public string? RevokedByIp { get; set; }

    /// <summary>The replacement token's value when this one was rotated.</summary>
    public string? ReplacedByToken { get; set; }

    /// <summary>True once the token's lifetime has elapsed.</summary>
    public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;

    /// <summary>True if the token was explicitly revoked.</summary>
    public bool IsRevoked => RevokedAtUtc is not null;

    /// <summary>A token is usable when it is neither expired nor revoked.</summary>
    public bool IsActive => !IsExpired && !IsRevoked;
}
