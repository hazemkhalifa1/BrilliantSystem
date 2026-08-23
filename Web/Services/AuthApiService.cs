using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAtUtc { get; set; }
    public DateTime RefreshTokenExpiresAtUtc { get; set; }
    public string UserId { get; set; } = string.Empty;
}

public record LoginRequest(string Email, string Password);
public record RefreshRequest(string RefreshToken);

/// <summary>
/// Raw auth HTTP calls - deliberately NOT routed through AuthHandler to avoid recursion.
/// </summary>
public class AuthApiService
{
    private readonly HttpClient _http;

    public AuthApiService(HttpClient http) => _http = http;

    public async Task<AuthResponseDto?> LoginAsync(string email, string password, CancellationToken ct = default)
        => await SendAsync("Auth/login", new LoginRequest(email, password), ct);

    public async Task<AuthResponseDto?> RefreshAsync(string refreshToken, CancellationToken ct = default)
        => await SendAsync("Auth/refresh", new RefreshRequest(refreshToken), ct);

    private async Task<AuthResponseDto?> SendAsync<TBody>(string url, TBody body, CancellationToken ct)
    {
        using var response = await _http.PostAsJsonAsync(url, body, ct);
        var raw = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            string message;
            try
            {
                var env = await System.Text.Json.JsonSerializer.DeserializeAsync<Envelope>(
                    new MemoryStream(System.Text.Encoding.UTF8.GetBytes(raw)), ApiClient.JsonOpts, ct);
                message = env?.Message ?? "Login failed.";
            }
            catch
            {
                message = $"HTTP {(int)response.StatusCode}";
            }
            throw new ApiException(message, (int)response.StatusCode);
        }

        var ok = System.Text.Json.JsonSerializer.Deserialize<Envelope>(raw, ApiClient.JsonOpts);
        if (ok is null || !ok.Success)
            throw new ApiException(ok?.Message ?? "Login failed.", (int)response.StatusCode);

        return System.Text.Json.JsonSerializer.Deserialize<AuthResponseDto>(
            ok.Data.GetRawText(), ApiClient.JsonOpts);
    }

    private sealed class Envelope
    {
        public bool Success { get; set; }
        public System.Text.Json.JsonElement Data { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();
    }
}
