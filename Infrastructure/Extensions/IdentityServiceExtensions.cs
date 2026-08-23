using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace BrilliantSystem.Infrastructure.Extensions;

/// <summary>
/// Wires up ASP.NET Core Identity (UserManager + RoleManager) backed by
/// the EF Core store. <c>AddIdentityCore</c> is used (instead of
/// <c>AddIdentity</c>) because we authenticate with JWT, not cookies.
/// </summary>
public static class IdentityServiceExtensions
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services)
    {
        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                // Password policy.
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // Users are identified by a unique email.
                options.User.RequireUniqueEmail = true;

                // Lockout protects against brute-force login attempts.
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            // Registers UserManager<ApplicationUser>.
            .AddUserManager<UserManager<ApplicationUser>>()
            // Registers RoleManager<IdentityRole<Guid>> and the role validators.
            .AddRoles<IdentityRole<Guid>>()
            // Registers the EF Core UserStore/RoleStore implementations.
            .AddEntityFrameworkStores<AppDbContext>()
            // Registers the token providers required by GeneratePasswordResetTokenAsync etc.
            .AddDefaultTokenProviders();

        return services;
    }
}
