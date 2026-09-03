using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace BrilliantSystem.Infrastructure.Persistence;

/// <summary>
/// Lets the EF Core design-time tools (Add-Migration / Update-Database)
/// build a <see cref="AppDbContext"/> without having to boot the whole API
/// host. Resolves the connection string from a nearby appsettings.json so
/// migrations can be generated from any startup project.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = ResolveConnectionString();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString, sql => sql
                .MigrationsAssembly(typeof(AppDbContextFactory).Assembly.FullName))
            .Options;

        return new AppDbContext(options);
    }

    private static string ResolveConnectionString()
    {
        var config = BuildConfiguration();
        var connection = config.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException(
                "Could not find 'ConnectionStrings:DefaultConnection' in appsettings.json.");

        return connection;
    }

    private static IConfiguration BuildConfiguration()
    {
        var config = TryFind("appsettings.json");

        if (config is not null)
            return config;

        throw new InvalidOperationException(
            "Could not locate an appsettings.json with a DefaultConnection. " +
            "Run Add-Migration from the API project or set the 'ConnectionStrings__DefaultConnection' environment variable.");
    }

    /// <summary>
    /// Looks for a settings file containing a DefaultConnection by walking up to
    /// the repository root and, if that fails, scanning common sibling project
    /// folders (e.g. API/appsettings.json). This keeps design-time migration
    /// generation working no matter which project is the startup project.
    /// </summary>
    private static IConfiguration? TryFind(string fileName)
    {
        var start = new DirectoryInfo(Directory.GetCurrentDirectory());

        // 1. Walk up the directory tree from the current directory.
        for (var current = start; current is not null; current = current.Parent)
        {
            var candidate = Load(current.FullName, fileName);
            if (candidate is not null)
                return candidate;
        }

        // 2. Walk ancestors again, but this time inspect each directory's
        //    immediate subdirectories (covers the API project when the startup
        //    project is a sibling such as Infrastructure).
        for (var current = start; current is not null; current = current.Parent)
        {
            if (!current.Exists)
                continue;

            foreach (var sub in current.EnumerateDirectories())
            {
                var candidate = Load(sub.FullName, fileName);
                if (candidate is not null)
                    return candidate;
            }
        }

        return null;
    }

    private static IConfiguration? Load(string basePath, string fileName)
    {
        var json = Path.Combine(basePath, fileName);
        if (!File.Exists(json))
            return null;

        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile(fileName, optional: true, reloadOnChange: false)
            .AddEnvironmentVariables();

        var config = builder.Build();
        return string.IsNullOrWhiteSpace(config.GetConnectionString("DefaultConnection"))
            ? null
            : config;
    }
}
