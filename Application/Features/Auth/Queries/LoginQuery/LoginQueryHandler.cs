using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Auth.Responses;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Auth.Queries;

/// <summary>
/// Validates the supplied email/password against ASP.NET Core Identity.
/// The same generic error is returned for an unknown user and a wrong
/// password so we never leak which emails are registered.
/// </summary>
public sealed class LoginQueryHandler : IQueryHandler<LoginQuery, AuthResponse>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginQueryHandler(
        UserManager<ApplicationUser> userManager,
        IJwtTokenService jwtTokenService)
    {
        _userManager = userManager;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        var token = await _jwtTokenService.GenerateTokensAsync(user, null, cancellationToken);
        return AuthResponse.MapToResponse(token);
    }
}
