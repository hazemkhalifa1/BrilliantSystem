namespace BrilliantSystem.Web.Services;

public enum TokenRefreshOutcome
{
    AlreadyValid,
    Refreshed,
    Rejected,
    Failed
}

public readonly record struct TokenRefreshResult(TokenRefreshOutcome Outcome, bool SessionUpdated)
{
    public bool IsValid => Outcome is TokenRefreshOutcome.AlreadyValid or TokenRefreshOutcome.Refreshed;
}

/// <summary>
/// Coordinates access-token refreshes within a Blazor circuit so concurrent API
/// calls or auth-state checks share a single-flight refresh instead of racing on
/// the single-use rotated refresh token.
/// </summary>
public sealed class TokenRefreshService : IDisposable
{
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly SessionState _session;
    private readonly AuthApiService _authApi;
    private readonly ILogger<TokenRefreshService> _logger;

    public TokenRefreshService(
        SessionState session,
        AuthApiService authApi,
        ILogger<TokenRefreshService> logger)
    {
        _session = session;
        _authApi = authApi;
        _logger = logger;
    }

    public async Task<TokenRefreshResult> EnsureValidAccessTokenAsync(
        bool forceRefresh = false,
        string? failedAccessToken = null,
        CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            if (_session.Current is null)
                await _session.LoadAsync();

            if (_session.Current is null)
                return new TokenRefreshResult(TokenRefreshOutcome.Failed, false);

            if (!forceRefresh)
            {
                if (_session.HasValidToken)
                    return new TokenRefreshResult(TokenRefreshOutcome.AlreadyValid, false);

                var previousAccessToken = _session.Current.AccessToken;
                if (await _session.ReloadFromStorageAsync() && _session.HasValidToken)
                {
                    var changed = !string.Equals(_session.Current.AccessToken, previousAccessToken, StringComparison.Ordinal);
                    return new TokenRefreshResult(
                        changed ? TokenRefreshOutcome.Refreshed : TokenRefreshOutcome.AlreadyValid,
                        changed);
                }
            }
            else
            {
                // Another concurrent request in this circuit already rotated the token.
                if (!string.IsNullOrEmpty(failedAccessToken)
                    && !string.Equals(_session.Current.AccessToken, failedAccessToken, StringComparison.Ordinal)
                    && _session.HasValidToken)
                {
                    return new TokenRefreshResult(TokenRefreshOutcome.AlreadyValid, false);
                }

                // Another tab/circuit may have already rotated and persisted a newer token.
                var previousAccessToken = _session.Current.AccessToken;
                if (await _session.ReloadFromStorageAsync()
                    && !string.Equals(_session.Current.AccessToken, previousAccessToken, StringComparison.Ordinal)
                    && _session.HasValidToken)
                {
                    return new TokenRefreshResult(TokenRefreshOutcome.Refreshed, true);
                }
            }

            var refreshToken = _session.Current?.RefreshToken;
            if (string.IsNullOrWhiteSpace(refreshToken))
                return new TokenRefreshResult(TokenRefreshOutcome.Failed, false);

            try
            {
                // Keep the HTTP refresh independent of the caller's CancellationToken so a
                // component disposal doesn't abort persisting an already-rotated token.
                var auth = await _authApi.RefreshAsync(refreshToken, CancellationToken.None);
                if (auth is null || string.IsNullOrWhiteSpace(auth.AccessToken))
                    return new TokenRefreshResult(TokenRefreshOutcome.Failed, false);

                _session.Set(auth);
                await _session.PersistAsync();
                return new TokenRefreshResult(TokenRefreshOutcome.Refreshed, true);
            }
            catch (ApiException ex) when (ex.StatusCode is 400 or 401)
            {
                // If another browser tab rotated the token just before our request landed,
                // pick up the newer session from storage instead of signing both tabs out.
                if (await _session.ReloadFromStorageAsync()
                    && !string.Equals(_session.Current?.RefreshToken, refreshToken, StringComparison.Ordinal)
                    && _session.HasValidToken)
                {
                    return new TokenRefreshResult(TokenRefreshOutcome.Refreshed, true);
                }

                _logger.LogWarning("Refresh token rejected ({Status}).", ex.StatusCode);
                return new TokenRefreshResult(TokenRefreshOutcome.Rejected, false);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Token refresh failed.");
                return new TokenRefreshResult(TokenRefreshOutcome.Failed, false);
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    public void Dispose() => _lock.Dispose();
}
