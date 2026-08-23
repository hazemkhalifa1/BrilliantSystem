namespace BrilliantSystem.Domain.Common;

/// <summary>
/// Well-known authorization policy names registered in JwtServiceExtensions.
/// </summary>
public static class Policies
{
    public const string RequireAdmin = nameof(RequireAdmin);
}
