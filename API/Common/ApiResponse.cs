namespace BrilliantSystem.Api.Common;

/// <summary>
/// Uniform response envelope returned by every endpoint.
/// Success cases carry the payload in <see cref="Data"/>, failures carry
/// human-readable messages in <see cref="Errors"/> and are produced by the
/// global exception-handling middleware.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }

    public T? Data { get; set; }

    public string Message { get; set; } = string.Empty;

    public List<string> Errors { get; set; } = [];

    public static ApiResponse<T> SuccessResult(T? data, string message = "Request completed successfully.")
        => new() { Success = true, Data = data, Message = message };

    public static ApiResponse<T> FailureResult(string message, IEnumerable<string>? errors = null)
        => new() { Success = false, Message = message, Errors = errors?.ToList() ?? [] };
}
