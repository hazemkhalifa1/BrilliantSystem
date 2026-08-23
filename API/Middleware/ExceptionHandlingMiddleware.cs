using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common.Exceptions;
using FluentValidation;
using System.Net;
using System.Text.Json;


namespace BrilliantSystem.Api.Middleware;

/// <summary>
/// Global exception handler registered first in the pipeline. Application
/// exceptions are translated into the appropriate HTTP status codes and a
/// uniform <see cref="ApiResponse{T}"/> body; unexpected exceptions are
/// logged and returned as a generic 500.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ApiValidationExceptionResponse ex)
        {
            var errors = ex.Errors?
                .Select(e => string.IsNullOrWhiteSpace(e.PropertyName)
                    ? e.ErrorMessage
                    : $"{e.PropertyName}: {e.ErrorMessage}")
                .ToList();

            await WriteErrorAsync(context, (int)ex.StatusCode, ex.Message, errors);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .GroupBy(e => (e.PropertyName, e.ErrorMessage))
                .Select(g => g.First())
                .Select(e => string.IsNullOrWhiteSpace(e.PropertyName)
                    ? e.ErrorMessage
                    : $"{e.PropertyName}: {e.ErrorMessage}")
                .ToList();

            await WriteErrorAsync(context, StatusCodes.Status400BadRequest, ex.Message, errors);
        }
        catch (UnauthorizedException ex)
        {
            await WriteErrorAsync(context, StatusCodes.Status401Unauthorized, ex.Message);
            _logger.LogError(ex.Message, ex);
        }
        catch (NotFoundException ex)
        {
            await WriteErrorAsync(context, StatusCodes.Status404NotFound, ex.Message);
            _logger.LogError(ex.Message, ex);
        }
        catch (ConflictException ex)
        {
            await WriteErrorAsync(context, StatusCodes.Status409Conflict, ex.Message);
            _logger.LogError(ex.Message, ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception while processing {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await WriteErrorAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred while processing your request.");
        }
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
