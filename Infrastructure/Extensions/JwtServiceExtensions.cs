using System.Text;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Infrastructure.Authorization;
using BrilliantSystem.Infrastructure.Common;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace BrilliantSystem.Infrastructure.Extensions;

/// <summary>
/// Configures JWT bearer authentication. Every request carrying a valid
/// "Authorization: Bearer &lt;token&gt;" header is validated against the
/// issuer, audience, signing key and lifetime before it reaches the controller.
/// </summary>
public static class JwtServiceExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("JWT").Get<JwtSettings>()
            ?? throw new InvalidOperationException("The 'JWT' configuration section is missing.");

        if (jwtSettings.Secret.Length < 32)
        {
            throw new InvalidOperationException("The JWT secret must be at least 32 characters (256 bits) for HS256.");
        }

        // Makes IOptions<JwtSettings> available for JwtTokenService.
        services.Configure<JwtSettings>(configuration.GetSection("JWT"));

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret));

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false; // set true behind TLS in production
                options.SaveToken = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = signingKey,

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                };
            });

        // Permission-based authorization. Any policy named
        // "<Module>.<Action>" (see Domain/Common/Permissions.cs) is resolved
        // dynamically into a PermissionRequirement; the handler grants it when
        // the JWT carries the matching permission claim (Admin bypass).
        //
        // NOTE: AddAuthorization() internally does TryAddSingleton<IAuthorizationPolicyProvider,
        // DefaultAuthorizationPolicyProvider>(), so the dynamic provider must REPLACE it
        // (or be registered first) - otherwise the default one wins and every permission
        // policy throws "The AuthorizationPolicy named: 'X' was not found."
        services.Replace(ServiceDescriptor.Singleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>());
        services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();

        // Role-based authorization policy usable with [Authorize(Policy = "...")].
        services.AddAuthorization(options =>
        {
            options.AddPolicy(Policies.RequireAdmin, policy => policy.RequireRole(Roles.Admin));
        });

        return services;
    }
}
