namespace BrilliantSystem.Infrastructure.Common;

/// <summary>
/// Strongly-typed settings bound from the "JWT" section of configuration.
/// Registered with <c>services.Configure&lt;JwtSettings&gt;()</c> and injected
/// via <c>IOptions&lt;JwtSettings&gt;</c>.
/// </summary>
public class JwtSettings
{
    public string Secret { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public int AccessTokenExpiryMinutes { get; set; }

    public int RefreshTokenExpiryDays { get; set; }
}
