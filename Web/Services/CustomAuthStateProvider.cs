using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace BrilliantSystem.Web.Services;

public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly SessionState _session;

    public CustomAuthStateProvider(SessionState session) => _session = session;

    /// <summary>Principal of the last resolved state, or null when anonymous.</summary>
    public ClaimsPrincipal? CurrentUser { get; private set; }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var stored = await _session.LoadAsync();
        if (stored is null || string.IsNullOrWhiteSpace(stored.AccessToken))
        {
            CurrentUser = null;
            return Unauthenticated();
        }

        if (stored.AccessTokenExpiresAtUtc < DateTime.UtcNow && !string.IsNullOrWhiteSpace(stored.RefreshToken))
        {
            // Access token expired - report unauthenticated for routing purposes;
            // the AuthHandler still refreshes transparently for API calls.
            CurrentUser = null;
            return Unauthenticated();
        }

        var principal = SessionState.BuildPrincipal(stored);
        CurrentUser = principal;
        return new AuthenticationState(principal);
    }

    public void NotifySignIn(UserSession session)
    {
        _session.Set(session);
        var principal = SessionState.BuildPrincipal(_session.Current!);
        CurrentUser = principal;
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(principal)));
    }

    /// <summary>
    /// Rebuilds the principal after the access token was refreshed. Permissions
    /// are embedded in the JWT, so HasClaim("permission", ...) must be re-read
    /// from the new token or the UI keeps showing the pre-refresh state.
    /// </summary>
    public void NotifyTokenRefreshed()
    {
        var session = _session.Current;
        if (session is null || string.IsNullOrWhiteSpace(session.AccessToken))
            return;

        var principal = SessionState.BuildPrincipal(session);
        CurrentUser = principal;
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(principal)));
    }

    public async Task NotifySignOutAsync()
    {
        await _session.ClearPersistedAsync();
        CurrentUser = null;
        NotifyAuthenticationStateChanged(Task.FromResult(Unauthenticated()));
    }

    private static AuthenticationState Unauthenticated()
        => new(new ClaimsPrincipal(new ClaimsIdentity()));
}
