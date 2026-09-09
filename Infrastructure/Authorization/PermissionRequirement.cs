using Microsoft.AspNetCore.Authorization;

namespace BrilliantSystem.Infrastructure.Authorization;

/// <summary>
/// Authorization requirement for a single permission (e.g. "Finance.Cash.Create").
/// The <see cref="PermissionAuthorizationHandler"/> succeeds when the current
/// principal carries a matching <c>permission</c> claim, or is an Admin.
/// </summary>
public sealed class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission { get; }

    public PermissionRequirement(string permission) => Permission = permission;
}