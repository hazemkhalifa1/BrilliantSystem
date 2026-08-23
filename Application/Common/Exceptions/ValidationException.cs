namespace BrilliantSystem.Application.Common.Exceptions;

/// <summary>
/// Thrown by the FluentValidation pipeline behavior when one or more
/// validation rules fail. The global exception middleware translates it
/// into a 400 Bad Request with the list of error messages.
/// </summary>
public class ValidationException : Exception
{
    /// <summary>Human-readable validation errors, one per message.</summary>
    public IReadOnlyCollection<string> Errors { get; }

    public ValidationException(IEnumerable<string> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors.ToArray();
    }
}
