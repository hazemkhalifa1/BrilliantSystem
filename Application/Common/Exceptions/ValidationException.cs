using System.Net;

namespace BrilliantSystem.Application.Common.Exceptions;

/// <summary>
/// Thrown by the FluentValidation pipeline behavior when one or more
/// validation rules fail. The global exception middleware translates it
/// into a 400 Bad Request carrying the individual field errors.
/// </summary>
public class ApiValidationExceptionResponse : Exception
{
    public HttpStatusCode StatusCode { get; }

    public IEnumerable<ValidationError>? Errors { get; }

    public ApiValidationExceptionResponse(HttpStatusCode statusCode, IEnumerable<ValidationError>? errors, string? message = null)
        : base(message ?? "Validation failed.")
    {
        StatusCode = statusCode;
        Errors = errors;
    }
}
