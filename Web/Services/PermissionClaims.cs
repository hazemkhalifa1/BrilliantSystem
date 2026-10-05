using System.Security.Claims;

namespace BrilliantSystem.Web.Services;

/// <summary>
/// Permission checks against the claims embedded in the access token.
/// Admin keeps its implicit full access, matching the API-side
/// PermissionAuthorizationHandler.
/// </summary>
public static class PermissionClaims
{
    public static bool Has(this ClaimsPrincipal? user, string permission)
    {
        if (user is null) return false;
        if (user.IsInRole("Admin")) return true;
        return user.HasClaim("permission", permission);
    }

    public static bool HasAny(this ClaimsPrincipal? user, string prefix)
    {
        if (user is null) return false;
        if (user.IsInRole("Admin")) return true;
        return user.Claims.Any(c => c.Type == "permission"
            && c.Value.StartsWith(prefix + ".", StringComparison.OrdinalIgnoreCase));
    }
}