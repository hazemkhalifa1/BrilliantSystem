using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Interfaces;
using BrilliantSystem.Infrastructure.Common;
using BrilliantSystem.Infrastructure.Persistence;
using BrilliantSystem.Infrastructure.Persistence.Repositories;
using BrilliantSystem.Infrastructure.Persistence.UnitOfWork;
using BrilliantSystem.Infrastructure.Services;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BrilliantSystem.Infrastructure.Extensions;

/// <summary>
/// Entry point that registers every Infrastructure concern: the DbContext,
/// repositories, the Unit of Work, the JWT service, Identity, JWT auth and
/// the notification subsystem. The API layer only needs to call
/// <c>services.AddInfrastructure(config)</c>.
/// </summary>
public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. EF Core (Code-First). Migrations live in this assembly.
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql => sql.MigrationsAssembly(typeof(InfrastructureServiceExtensions).Assembly.FullName)));

        // 2. Unit of Work + repositories.
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        // 3. Application-facing services.
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<ISequenceService, SequenceService>();

        // 3b. Background attendance sync (pulls raw logs from the device and
        //     folds them into per-day TimeIn/TimeOut records in the DB).
        services.AddHostedService<AttendanceSyncService>();
        services.AddHostedService<HRSyncService>();

        // 4. ASP.NET Core Identity (UserManager / RoleManager).
        services.AddIdentityServices();

        // 5. JWT bearer authentication + authorization policies.
        services.AddJwtAuthentication(configuration);

        // 6. Notification subsystem (channels, FCM, e-mail).
        services.AddNotificationServices();

        // 7. Strongly-typed options for Firebase + e-mail settings.
        services.Configure<FirebaseSettings>(configuration.GetSection("Firebase"));
        services.Configure<EmailSettings>(configuration.GetSection("Email"));

        // 8. Initialize the Firebase Admin SDK once at startup (no-op if not configured).
        InitializeFirebase(configuration);

        return services;
    }

    /// <summary>
    /// Creates the default <see cref="FirebaseApp"/> from the service-account
    /// file. The file may be absent in local/dev environments — in that case
    /// the app still starts and push channel calls become no-ops.
    /// </summary>
    private static void InitializeFirebase(IConfiguration configuration)
    {
        var settings = configuration.GetSection("Firebase").Get<FirebaseSettings>();

        if (settings is null ||
            string.IsNullOrWhiteSpace(settings.CredentialsFilePath) ||
            !File.Exists(settings.CredentialsFilePath))
        {
            return;
        }

        try
        {
            // Already initialized (e.g. default app created earlier)?
            _ = FirebaseApp.DefaultInstance;
            return;
        }
        catch (InvalidOperationException)
        {
            // Expected: default app not created yet.
        }

        FirebaseApp.Create(new AppOptions
        {
#pragma warning disable CS0618 // GoogleCredential.FromFile is the documented Firebase pattern; CredentialFactory's generic overload is not a drop-in for JSON service-account keys.
            Credential = GoogleCredential.FromFile(settings.CredentialsFilePath),
#pragma warning restore CS0618
            ProjectId = settings.ProjectId,
        });
    }
}
