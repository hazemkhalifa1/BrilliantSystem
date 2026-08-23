namespace BrilliantSystem.Application.Common.Exceptions;

/// <summary>
/// Thrown when a caller is not authenticated or the supplied credentials
/// are invalid. Translated into a 401 Unauthorized by the global middleware.
/// </summary>
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}
