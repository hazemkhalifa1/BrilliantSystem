namespace BrilliantSystem.Application.Common.Exceptions;

/// <summary>
/// Thrown when a request conflicts with the current state of the system,
/// e.g. registering an email that already exists.
/// Translated into a 409 Conflict by the global exception middleware.
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}
