using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Auth.Responses;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace BrilliantSystem.Application.Features.Auth.Commands;

/// <summary>
/// Creates the user through ASP.NET Core Identity, assigns the "User" role
/// and issues a token pair. Password hashing and all storage concerns are
/// delegated to Identity's UserManager — the handler only orchestrates.
/// </summary>
public sealed class RegisterCommandHandler : ICommandHandler<RegisterCommand, AuthResponse>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwtTokenService;

    public RegisterCommandHandler(
        UserManager<ApplicationUser> userManager,
        IJwtTokenService jwtTokenService)
    {
        _userManager = userManager;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Guard against duplicate accounts (validators cannot call the database).
        if (await _userManager.FindByEmailAsync(request.Email) is not null)
        {
            throw new ConflictException($"An account with email '{request.Email}' already exists.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            CreatedAt = DateTime.UtcNow,
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            throw new ApiValidationExceptionResponse(HttpStatusCode.BadRequest, createResult.Errors.Select(e => new ValidationError
            {
                ErrorMessage = e.Description,
                PropertyName = e.Code
            }));
        }

        await _userManager.AddToRoleAsync(user, global::BrilliantSystem.Domain.Common.Roles.User);

        var token = await _jwtTokenService.GenerateTokensAsync(user, null, cancellationToken);
        return AuthResponse.MapToResponse(token);
    }
}
