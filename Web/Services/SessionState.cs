using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Security.Claims;

namespace BrilliantSystem.Web.Services;

public class SessionState
{
    private const string StorageKey = "brilliant.session";

    private readonly ProtectedBrowserStorage _storage;
    private readonly ILogger<SessionState> _logger;

    public UserSession? Current { get; private set; }

    public SessionState(ProtectedLocalStorage storage, ILogger<SessionState> logger)
    {
        _storage = storage;
        _logger = logger;
    }

    public bool HasValidToken =>
        !string.IsNullOrWhiteSpace(Current?.AccessToken) &&
        Current!.AccessTokenExpiresAtUtc > DateTime.UtcNow.AddSeconds(30);

    public void Set(UserSession session)
    {
        Current = session;
        var email = ReadEmailFromJwt(session.AccessToken);
        if (!string.IsNullOrEmpty(email)) Current.Email = email;
    }

    public void Set(AuthResponseDto auth) =>
        Set(new UserSession
        {
            AccessToken = auth.AccessToken,
            RefreshToken = auth.RefreshToken,
            AccessTokenExpiresAtUtc = auth.AccessTokenExpiresAtUtc,
            UserId = auth.UserId
        });

    public void Clear() => Current = null;

    public async Task PersistAsync()
    {
        if (Current is null) return;
        try { await _storage.SetAsync(StorageKey, Current); }
        catch (Exception ex) { _logger.LogWarning(ex, "Could not persist session."); }
    }

    public async Task<UserSession?> LoadAsync()
    {
        if (Current is not null) return Current;
        try
        {
            var result = await _storage.GetAsync<UserSession>(StorageKey);
            if (result.Success && result.Value is not null)
                Set(result.Value);
            else
                Current = null;
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "No persisted session (prerender or storage unavailable).");
        }
        return Current;
    }

    /// <summary>
    /// Re-reads the persisted session from browser storage even when an in-memory
    /// session already exists (e.g. to pick up a token rotated by another tab).
    /// </summary>
    public async Task<bool> ReloadFromStorageAsync()
    {
        try
        {
            var result = await _storage.GetAsync<UserSession>(StorageKey);
            if (result.Success && result.Value is not null)
            {
                Set(result.Value);
                return true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Could not reload session from storage.");
        }
        return false;
    }

    public async Task ClearPersistedAsync()
    {
        Clear();
        try { await _storage.DeleteAsync(StorageKey); }
        catch { }
    }

    public static ClaimsPrincipal BuildPrincipal(UserSession session)
    {
        var identity = new ClaimsIdentity(
            ParseClaims(session),
            authenticationType: "BrilliantJwt",
            nameType: ClaimTypes.Email,
            roleType: ClaimTypes.Role);
        return new ClaimsPrincipal(identity);
    }

    private static IEnumerable<Claim> ParseClaims(UserSession session)
    {
        var claims = new List<Claim>();
        try
        {
            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(session.AccessToken);
            claims.AddRange(jwt.Claims);

            var emailClaim = claims.FirstOrDefault(c => c.Type == "email" || c.Type.EndsWith("/emailaddress"));
            if (emailClaim is null && !string.IsNullOrEmpty(session.Email))
                claims.Add(new Claim(ClaimTypes.Email, session.Email));

            var nameIdentifier = claims.FirstOrDefault(c => c.Type.EndsWith("/nameidentifier") || c.Type == "sub");
            if (nameIdentifier is not null)
                claims.Add(new Claim(ClaimTypes.NameIdentifier, nameIdentifier.Value));
        }
        catch
        {
            if (!string.IsNullOrEmpty(session.Email))
                claims.Add(new Claim(ClaimTypes.Email, session.Email));
        }
        return claims;
    }

    private static string ReadEmailFromJwt(string token)
    {
        try
        {
            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            return jwt.Claims.FirstOrDefault(c =>
                c.Type == "email" || c.Type.EndsWith("/emailaddress"))?.Value ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }
}
