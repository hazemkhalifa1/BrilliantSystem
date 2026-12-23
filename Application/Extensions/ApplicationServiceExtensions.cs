using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Application.Services;
using BrilliantSystem.Application.Services.Accounts;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace BrilliantSystem.Application.Extensions;

/// <summary>
/// Registers the Application layer services:
///  - MediatR (commands, queries, handlers) via assembly scanning
///  - All FluentValidation validators via assembly scanning
///  - The validation pipeline behavior into the MediatR pipeline
///  - Application services such as <see cref="IAccountService"/>
/// </summary>
public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        Assembly assembly = typeof(ApplicationServiceExtensions).Assembly;

        // 1. MediatR: registers every IRequest/INotification handler in the assembly.
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        // 2. FluentValidation: registers every AbstractValidator<T> in the assembly.
        services.AddValidatorsFromAssembly(assembly);

        // 3. Cross-cutting pipeline behavior: runs validators before every handler.
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // 4. Application services.
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IZKTecoService, ZKTecoService>();
        services.AddScoped<IRequestService, RequestService>();
        services.AddScoped<ICustomerService, CustomerService>();

        // 5. Some legacy handlers inject the non-generic ILogger rather than
        //    the open generic ILogger<T>; back it with a named logger.
        services.AddTransient<ILogger>(sp =>
            sp.GetRequiredService<ILoggerFactory>().CreateLogger("BrilliantSystem.Application"));

        return services;
    }
}
