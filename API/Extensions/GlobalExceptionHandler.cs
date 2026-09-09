using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Api.Extensions;

/// <summary>
/// Global exception handler following the UseExceptionHandler pipeline
/// pattern: application exceptions are translated into the appropriate HTTP
/// status codes and a uniform <see cref="ApiResponse{T}"/> body; unexpected
/// exceptions are logged and returned as a generic 500.
/// </summary>
public static class GlobalExceptionHandler
{
    public static void HandelExceptions(this WebApplication app)
    {
        app.UseExceptionHandler(error =>
        {
            error.Run(async context =>
            {
                var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
                if (exception is null) return;

                switch (exception)
                {
                    case ApiValidationExceptionResponse ex:
                        await WriteErrorAsync(
                            context,
                            (int)ex.StatusCode,
                            ex.Message,
                            ex.Errors?.Select(e => string.IsNullOrWhiteSpace(e.PropertyName)
                                ? e.ErrorMessage
                                : $"{e.PropertyName}: {e.ErrorMessage}"));
                        return;

                    case ValidationException ex:
                        await WriteErrorAsync(
                            context,
                            StatusCodes.Status400BadRequest,
                            ex.Message,
                            ex.Errors
                                .GroupBy(e => (e.PropertyName, e.ErrorMessage))
                                .Select(g => g.First())
                                .Select(e => string.IsNullOrWhiteSpace(e.PropertyName)
                                    ? e.ErrorMessage
                                    : $"{e.PropertyName}: {e.ErrorMessage}"));
                        return;

                    case UnauthorizedException ex:
                        await WriteErrorAsync(context, StatusCodes.Status401Unauthorized, ex.Message);
                        return;

                    case NotFoundException ex:
                        await WriteErrorAsync(context, StatusCodes.Status404NotFound, ex.Message);
                        return;

                    case ConflictException ex:
                        await WriteErrorAsync(context, StatusCodes.Status409Conflict, ex.Message);
                        return;

                    case DbUpdateConcurrencyException ex:
                        context.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("GlobalExceptionHandler")
                            .LogWarning(ex, "Concurrency conflict while processing {Method} {Path}",
                                context.Request.Method, context.Request.Path);

                        await WriteErrorAsync(
                            context,
                            StatusCodes.Status409Conflict,
                            "The record was modified by another user. Please refresh the page and try again.");
                        return;

                    default:
                        context.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("GlobalExceptionHandler")
                            .LogError(exception, "Unhandled exception while processing {Method} {Path}",
                                context.Request.Method, context.Request.Path);

                        await WriteErrorAsync(
                            context,
                            StatusCodes.Status500InternalServerError,
                            "An unexpected error occurred while processing your request.");
                        return;
                }
            });
        });
    }

    private static async Task WriteErrorAsync(
        HttpContext context,
        int statusCode,
        string message,
        IEnumerable<string>? errors = null)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var payload = ApiResponse<object>.FailureResult(message, errors);
        await context.Response.WriteAsJsonAsync(payload);
    }
}
