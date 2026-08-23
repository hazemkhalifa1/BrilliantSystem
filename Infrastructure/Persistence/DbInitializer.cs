using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BrilliantSystem.Infrastructure.Persistence;

/// <summary>
/// Applies pending migrations and seeds the well-known roles plus a
/// default administrator account. Called once from Program.cs at startup.
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;

        var dbContext = provider.GetRequiredService<AppDbContext>();
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

        // Create the database schema from the Code-First model.
        await dbContext.Database.MigrateAsync();

        // Seed roles.
        foreach (var role in new[] { Roles.Admin, Roles.User })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = role });
            }
        }

        // Seed a default administrator (change the password in production!).
        const string adminEmail = "Admin@brilliant-eng.com";

        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin is not null)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(existingAdmin);
            await userManager.ResetPasswordAsync(existingAdmin, token, "P@ssw0rd");
            if (!await userManager.IsInRoleAsync(existingAdmin, Roles.Admin))
            {
                await userManager.AddToRoleAsync(existingAdmin, Roles.Admin);
            }
        }
        else
        {
            var admin = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "System",
                LastName = "Administrator",
                CreatedAt = DateTime.UtcNow,
            };

            var result = await userManager.CreateAsync(admin, "P@ssw0rd");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, Roles.Admin);
            }
        }

        // Seed the Chart of Accounts hierarchy from the embedded CHART data.
        await ChartOfAccountsSeeder.SeedAsync(dbContext);

        // Seed finance master data (banks, bank accounts, customers, suppliers).
        await FinanceSeeder.SeedAsync(dbContext);
    }
}
