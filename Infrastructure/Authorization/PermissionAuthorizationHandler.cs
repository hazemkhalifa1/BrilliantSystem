using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;

namespace BrilliantSystem.Infrastructure.Authorization;

/// <summary>
/// Grants a <see cref="PermissionRequirement"/> when the current principal
/// holds the matching permission claim. The built-in Admin role is a
/// super-user and short-circuits every permission check.
/// </summary>
public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var user = context.User;
        if (user is null || user.Identity?.IsAuthenticated != true)
        {
            return Task.CompletedTask;
        }

        // Admin is a super-user and implicitly owns every permission.
        if (user.IsInRole(Roles.Admin))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        if (user.HasClaim(claim =>
                claim.Type == Permissions.ClaimType &&
                string.Equals(claim.Value, requirement.Permission, StringComparison.OrdinalIgnoreCase)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}