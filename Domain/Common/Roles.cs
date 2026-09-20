namespace BrilliantSystem.Domain.Common;

/// <summary>
/// Well-known application roles. Kept as constants so that seeding,
/// authorization policies and role assignment all share the same values.
/// </summary>
public static class Roles
{
    public const string Admin = nameof(Admin);
    public const string User = nameof(User);
    public const string Employee = nameof(Employee);
}
