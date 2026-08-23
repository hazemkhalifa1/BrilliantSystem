namespace BrilliantSystem.Application.Common.Exceptions;

/// <summary>
/// Thrown when a requested resource does not exist.
/// Translated into a 404 Not Found by the global exception middleware.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }

    public NotFoundException(string entityName, object key)
        : base($"Entity \"{entityName}\" ({key}) was not found.") { }
}
