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
    private readonly SessionState _session;
    private readonly AuthApiService _authApi;
    private readonly CustomAuthStateProvider _authState;
    private readonly ILogger<ApiClient> _logger;
    private bool _hydrated;

    public ApiClient(
        HttpClient http,
        SessionState session,
        AuthApiService authApi,
        CustomAuthStateProvider authState,
        ILogger<ApiClient> logger)
    {
        _http = http;
        _session = session;
        _authApi = authApi;
        _authState = authState;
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

    public async Task<T?> PatchAsync<T>(string url, CancellationToken ct = default)
        => await SendAsync<T>(new HttpMethod("PATCH"), url, body: null, ct);

    public async Task<T?> PostMultipartAsync<T>(HttpMethod method, string url, MultipartFormDataContent content, CancellationToken ct = default)
    {
        var response = await SendWithAuthAsync(
            () => new HttpRequestMessage(method, url) { Content = content }, ct);
        using (response)
        {
            var raw = await response.Content.ReadAsStringAsync(ct);
            var status = (int)response.StatusCode;

            if (!response.IsSuccessStatusCode)
                throw UnwrapError(raw, status);

            var envelope = System.Text.Json.JsonSerializer.Deserialize<ApiEnvelope<T>>(raw, JsonOpts);
            if (envelope is null || !envelope.Success)
                throw new ApiException(envelope?.Message ?? "Request failed.", status, envelope?.Errors);
            return envelope.Data;
        }
    }

    public async Task<byte[]> GetFileAsync(string url, CancellationToken ct = default)
    {
        var response = await SendWithAuthAsync(() => new HttpRequestMessage(HttpMethod.Get, url), ct);
        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var raw = await response.Content.ReadAsStringAsync(ct);
                throw UnwrapError(raw, (int)response.StatusCode);
            }
            return await response.Content.ReadAsByteArrayAsync(ct);
        }
    }

    private async Task<T?> SendAsync<T>(HttpMethod method, string url, object? body, CancellationToken ct)
    {
        var response = await SendWithAuthAsync(() =>
        {
            var request = new HttpRequestMessage(method, url);
            if (body is not null)
                request.Content = JsonContent.Create(body, options: JsonOpts);
            return request;
        }, ct);

        using (response)
        {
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
    }

    /// <summary>
    /// Sends an HTTP request with the circuit's bearer token attached.
    /// Runs inside the Blazor circuit scope, so it reads the SAME SessionState
    /// that login populated - unlike the old factory-created AuthHandler whose
    /// scoped dependencies never saw the user's tokens.
    /// On 401 it transparently refreshes the token once and retries.
    /// </summary>
    private async Task<HttpResponseMessage> SendWithAuthAsync(
        Func<HttpRequestMessage> requestFactory, CancellationToken ct)
    {
        if (!_hydrated)
        {
            // Pull the persisted session from ProtectedLocalStorage once.
            // This is what makes hard page refreshes work again.
            await _session.LoadAsync();
            _hydrated = true;
        }

        await EnsureFreshTokenAsync(ct);

        var request = requestFactory();
        AttachToken(request);
        var response = await _http.SendAsync(request, ct);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && _session.Current is not null)
        {
            response.Dispose();
            if (await TryRefreshAsync(ct))
            {
                request = requestFactory();
                AttachToken(request);
                response = await _http.SendAsync(request, ct);
            }
            else
            {
                throw new ApiException("Session expired. Please sign in again.", 401);
            }
        }

        return response;
    }

    private void AttachToken(HttpRequestMessage request)
    {
        var token = _session.Current?.AccessToken;
        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    private async Task EnsureFreshTokenAsync(CancellationToken ct)
    {
        if (_session.Current is null) return;
        if (_session.HasValidToken) return;
        await TryRefreshAsync(ct);
    }

    private async Task<bool> TryRefreshAsync(CancellationToken ct)
    {
        var refresh = _session.Current?.RefreshToken;
        if (string.IsNullOrWhiteSpace(refresh)) return false;

        try
        {
            var auth = await _authApi.RefreshAsync(refresh!, ct);
            if (auth is null || string.IsNullOrWhiteSpace(auth.AccessToken)) return false;
            _session.Set(auth);
            await _session.PersistAsync();
            return true;
        }
        catch (ApiException ex) when (ex.StatusCode is 400 or 401)
        {
            // Refresh token rejected - the session is dead. Sign out so the
            // Router sends the user to /login instead of showing a zombie page.
            _logger.LogWarning("Refresh token rejected ({Status}). Signing out.", ex.StatusCode);
            await _authState.NotifySignOutAsync();
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Token refresh failed.");
            return false;
        }
    }

    private static ApiException UnwrapError(string raw, int status)
    {
        string message;
        List<string> errors = new();
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(raw);
            var root = doc.RootElement;

            // 1) Our ApiEnvelope shape: { success, message, errors: [string] }
            if (root.TryGetProperty("message", out var msgProp) && msgProp.ValueKind == System.Text.Json.JsonValueKind.String)
                message = msgProp.GetString() ?? $"HTTP {status}";
            else if (root.TryGetProperty("title", out var titleProp) && titleProp.ValueKind == System.Text.Json.JsonValueKind.String)
                message = titleProp.GetString() ?? $"HTTP {status}";
            else
                message = $"HTTP {status}";

            // ApiEnvelope errors: array of strings
            if (root.TryGetProperty("errors", out var errorsProp))
            {
                if (errorsProp.ValueKind == System.Text.Json.JsonValueKind.Array)
                {
                    foreach (var e in errorsProp.EnumerateArray())
                        if (e.ValueKind == System.Text.Json.JsonValueKind.String && e.GetString() is { } s)
                            errors.Add(s);
                }
                else if (errorsProp.ValueKind == System.Text.Json.JsonValueKind.Object)
                {
                    // ProblemDetails shape: { errors: { "PhoneNumber": ["msg"] } }
                    foreach (var field in errorsProp.EnumerateObject())
                    {
                        if (field.Value.ValueKind == System.Text.Json.JsonValueKind.Array)
                        {
                            foreach (var m in field.Value.EnumerateArray())
                                if (m.ValueKind == System.Text.Json.JsonValueKind.String && m.GetString() is { } s)
                                    errors.Add($"{field.Name}: {s}");
                        }
                        else if (field.Value.ValueKind == System.Text.Json.JsonValueKind.String && field.Value.GetString() is { } s)
                        {
                            errors.Add($"{field.Name}: {s}");
                        }
                    }
                    // If we extracted ProblemDetails errors, use title as base only
                    // Compose will append them.
                }
            }

            // Fallback: if still no message and no errors, try full ApiEnvelope deserialization
            if (errors.Count == 0 && string.IsNullOrWhiteSpace(message))
            {
                var env = System.Text.Json.JsonSerializer.Deserialize<ApiEnvelope<object>>(raw, JsonOpts);
                message = env?.Message ?? message;
                if (env?.Errors is { Count: > 0 }) errors = env.Errors;
            }

            // If ProblemDetails with no top-level message but field errors exist, build readable title
            if (errors.Count > 0 && (message == $"HTTP {status}" || string.IsNullOrWhiteSpace(message)))
            {
                // Prefer the most useful field error as leading message
                message = errors[0].Contains(":") ? errors[0].Split(":", 2)[1].Trim() : errors[0];
                // Keep full list in Errors; message will be composed below
            }
        }
        catch
        {
            message = $"HTTP {status} - {raw}";
        }
        return new ApiException(ComposeMessage(message, errors), status, errors);
    }

    private static string ComposeMessage(string message, List<string> errors)
        => errors is { Count: > 0 }
            ? $"{message} [{string.Join(" | ", errors)}]"
            : message;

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
