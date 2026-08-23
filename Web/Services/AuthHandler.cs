namespace BrilliantSystem.Web.Services;

public class AuthHandler : DelegatingHandler
{
    private readonly SessionState _session;
    private readonly AuthApiService _authApi;
    private readonly CustomAuthStateProvider _authState;
    private readonly ILogger<AuthHandler> _logger;

    public AuthHandler(SessionState session, AuthApiService authApi,
        CustomAuthStateProvider authState, ILogger<AuthHandler> logger)
    {
        _session = session;
        _authApi = authApi;
        _authState = authState;
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        await EnsureFreshTokenAsync(cancellationToken);

        AttachToken(request);

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && _session.Current is not null)
        {
            response.Dispose();
            if (await TryRefreshAsync(cancellationToken))
            {
                var retry = await CloneAsync(request);
                AttachToken(retry);
                response = await base.SendAsync(retry, cancellationToken);
            }
            else
            {
                response = new HttpResponseMessage(System.Net.HttpStatusCode.Unauthorized)
                {
                    RequestMessage = request
                };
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

    private static async Task<HttpRequestMessage> CloneAsync(HttpRequestMessage req)
    {
        var clone = new HttpRequestMessage(req.Method, req.RequestUri)
        {
            Version = req.Version
        };
        foreach (var h in req.Headers)
            clone.Headers.TryAddWithoutValidation(h.Key, h.Value);

        if (req.Content is not null)
        {
            var ms = new MemoryStream();
            await req.Content.CopyToAsync(ms);
            ms.Position = 0;
            clone.Content = new StreamContent(ms);
            foreach (var h in req.Content.Headers)
                clone.Content.Headers.TryAddWithoutValidation(h.Key, h.Value);
        }
        return clone;
    }
}
