using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using BrilliantSystem.Infrastructure.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BrilliantSystem.Infrastructure.Services;

/// <summary>
/// Issues short-lived JWT access tokens and rotates/persists opaque
/// refresh tokens. Refresh tokens are stored in the database through the
/// Unit of Work so they can be validated, rotated and revoked server-side.
/// </summary>
public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _jwtSettings;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IUnitOfWork _unitOfWork;

    public JwtTokenService(
        IOptions<JwtSettings> jwtSettings,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IUnitOfWork unitOfWork)
    {
        _jwtSettings = jwtSettings.Value;
        _userManager = userManager;
        _roleManager = roleManager;
        _unitOfWork = unitOfWork;
    }

    public async Task<JwtToken> GeneratePortalTokensAsync(Employee employee, string? createdByIp = null, CancellationToken cancellationToken = default)
    {
        var accessToken = await CreatePortalAccessToken(employee);
        return new JwtToken(
            UserId: employee.Id.ToString(),
            AccessToken: accessToken,
            null,
            AccessTokenExpiresAtUtc: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
            null);
    }

    public async Task<JwtToken> GenerateTokensAsync(
        ApplicationUser user,
        string? createdByIp = null,
        CancellationToken cancellationToken = default)
    {
        var accessToken = await CreateAccessTokenAsync(user, cancellationToken);
        var refreshToken = CreateRefreshToken(user.Id, createdByIp);

        await _unitOfWork.Repository<RefreshToken>().AddAsync(refreshToken, cancellationToken);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return new JwtToken(
            UserId: user.Id.ToString(),
            AccessToken: accessToken,
            RefreshToken: refreshToken.Token,
            AccessTokenExpiresAtUtc: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
            RefreshTokenExpiresAtUtc: refreshToken.ExpiresAtUtc);
    }

    public async Task<JwtToken> RefreshAccessTokenAsync(
        string refreshToken,
        string? createdByIp = null,
        CancellationToken cancellationToken = default)
    {
        var storedToken = await _unitOfWork.Repository<RefreshToken>()
            .Query(x => x.Token == refreshToken)
            .Include(x => x.User)
            .SingleOrDefaultAsync(cancellationToken);

        if (storedToken is null || storedToken.User is null)
        {
            throw new UnauthorizedException("Invalid refresh token.");
        }

        if (!storedToken.IsActive)
        {
            // Reuse of a rotated/revoked token. Best practice is to flag the
            // owning user here for a possible security review.
            throw new UnauthorizedException("Refresh token is expired or revoked.");
        }

        var accessToken = await CreateAccessTokenAsync(storedToken.User, cancellationToken);

        // Rotation: revoke the current token and persist its replacement.
        var replacement = CreateRefreshToken(storedToken.UserId, createdByIp);

        storedToken.RevokedAtUtc = DateTime.UtcNow;
        storedToken.RevokedByIp = createdByIp;
        storedToken.ReplacedByToken = replacement.Token;

        _unitOfWork.Repository<RefreshToken>().Update(storedToken);
        await _unitOfWork.Repository<RefreshToken>().AddAsync(replacement, cancellationToken);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return new JwtToken(
            UserId: storedToken.User.Id.ToString(),
            AccessToken: accessToken,
            RefreshToken: replacement.Token,
            AccessTokenExpiresAtUtc: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
            RefreshTokenExpiresAtUtc: replacement.ExpiresAtUtc);
    }

    public async Task RevokeRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var storedToken = await _unitOfWork.Repository<RefreshToken>()
            .SingleOrDefaultAsync(x => x.Token == refreshToken, cancellationToken);

        if (storedToken is null || storedToken.IsRevoked)
        {
            return;
        }

        storedToken.RevokedAtUtc = DateTime.UtcNow;
        _unitOfWork.Repository<RefreshToken>().Update(storedToken);
        await _unitOfWork.CompleteAsync(cancellationToken);
    }

    /// <summary>
    /// Builds a signed JWT containing the user's id, email and roles.
    /// Expires quickly (see <see cref="JwtSettings.AccessTokenExpiryMinutes"/>).
    /// </summary>
    private async Task<string> CreateAccessTokenAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        };

        // Embed the user's roles so [Authorize(Roles = "...")] works.
        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        // Embed the permissions granted by the user's roles as "permission"
        // claims so [Authorize(Policy = Permissions.<Module>.<Action>)] works
        // without an extra lookup on every request.
        var addedPermissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var roleName in roles)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role is null) continue;

            var roleClaims = await _roleManager.GetClaimsAsync(role);
            foreach (var claim in roleClaims)
            {
                if (claim.Type != Permissions.ClaimType || string.IsNullOrWhiteSpace(claim.Value))
                    continue;

                if (addedPermissions.Add(claim.Value))
                {
                    claims.Add(new Claim(Permissions.ClaimType, claim.Value));
                }
            }
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var securityToken = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(securityToken);
    }

    /// <summary>Generates a cryptographically random, single-use refresh token.</summary>
    private RefreshToken CreateRefreshToken(Guid userId, string? ipAddress)
        => new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays),
            CreatedByIp = ipAddress ?? "unknown",
        };

    private async Task<string> CreatePortalAccessToken(Employee employee)
    {
        var now = DateTime.UtcNow;

var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, employee.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, employee.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, employee.Id.ToString()),
            new(Permissions.ClaimType, Permissions.LeaveRequests.Create),
            new(Permissions.ClaimType, Permissions.LeaveRequests.Cancel),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var securityToken = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(securityToken);
    }
}
