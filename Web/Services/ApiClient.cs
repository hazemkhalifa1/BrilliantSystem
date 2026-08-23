namespace BrilliantSystem.Web.Services;

public sealed class ApiException : Exception
{
    public List<string> Errors { get; }
    public int StatusCode { get; }

    public ApiException(string message, int statusCode = 400, List<string>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = errors ?? new List<string>();
    }
}

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly ILogger<ApiClient> _logger;

    public ApiClient(HttpClient http, ILogger<ApiClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string url, CancellationToken ct = default)
        => await SendAsync<T>(HttpMethod.Get, url, body: null, ct);

    public async Task<T?> PostAsync<TBody, T>(string url, TBody body, CancellationToken ct = default)
        => await SendAsync<T>(HttpMethod.Post, url, body, ct);

    public async Task<T?> PutAsync<TBody, T>(string url, TBody body, CancellationToken ct = default)
        => await SendAsync<T>(HttpMethod.Put, url, body, ct);

    public async Task DeleteAsync(string url, CancellationToken ct = default)
        => await SendAsync<object>(HttpMethod.Delete, url, body: null, ct);

    public async Task<T?> PostMultipartAsync<T>(string url, MultipartFormDataContent content, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
        using var response = await _http.SendAsync(request, ct);
        var raw = await response.Content.ReadAsStringAsync(ct);
        var status = (int)response.StatusCode;

        if (!response.IsSuccessStatusCode)
            throw UnwrapError(raw, status);

        var envelope = System.Text.Json.JsonSerializer.Deserialize<ApiEnvelope<T>>(raw, JsonOpts);
        if (envelope is null || !envelope.Success)
            throw new ApiException(envelope?.Message ?? "Request failed.", status, envelope?.Errors);
        return envelope.Data;
    }

    private async Task<T?> SendAsync<T>(HttpMethod method, string url, object? body, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, url);
        if (body is not null)
            request.Content = JsonContent.Create(body);

        using var response = await _http.SendAsync(request, ct);
        var raw = await response.Content.ReadAsStringAsync(ct);
        var status = (int)response.StatusCode;

        if (!response.IsSuccessStatusCode)
            throw UnwrapError(raw, status);

        try
        {
            var envelope = System.Text.Json.JsonSerializer.Deserialize<ApiEnvelope<T>>(raw, JsonOpts);
            if (envelope is null || !envelope.Success)
                throw new ApiException(envelope?.Message ?? "Request failed.", status, envelope?.Errors);

            return envelope.Data;
        }
        catch (System.Text.Json.JsonException)
        {
            _logger.LogError("Non-JSON response from {Url}: {Raw}", url, raw);
            throw new ApiException("Unexpected response format from API.", status);
        }
    }

    private static ApiException UnwrapError(string raw, int status)
    {
        string message;
        List<string> errors = new();
        try
        {
            var env = System.Text.Json.JsonSerializer.Deserialize<ApiEnvelope<object>>(raw, JsonOpts);
            message = env?.Message ?? $"HTTP {status}";
            if (env?.Errors is { Count: > 0 }) errors = env.Errors;
        }
        catch
        {
            message = $"HTTP {status} - {raw}";
        }
        return new ApiException(message, status, errors);
    }

    private static class JsonHolder { }
    internal static readonly System.Text.Json.JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
    };

    private sealed class ApiEnvelope<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();
    }
}
