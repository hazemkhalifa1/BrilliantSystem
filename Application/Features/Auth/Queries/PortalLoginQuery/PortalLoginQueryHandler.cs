using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Auth.Responses;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Auth.Queries;

/// <summary>
/// Validates the supplied email/password against ASP.NET Core Identity.
/// The same generic error is returned for an unknown user and a wrong
/// password so we never leak which emails are registered.
/// </summary>
public sealed class PortalLoginQueryHandler : IQueryHandler<PortalLoginQuery, AuthResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;

    public PortalLoginQueryHandler(IUnitOfWork unitOfWork, IJwtTokenService jwtTokenService)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> Handle(PortalLoginQuery request, CancellationToken cancellationToken)
    {
        var employee = await _unitOfWork.Repository<Employee>().Query(e => e.Email == request.Email).FirstOrDefaultAsync(cancellationToken);

if (employee is null ||
            !IsBcryptHash(employee.Password) ||
            !BCrypt.Net.BCrypt.Verify(request.Password, employee.Password))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        var token = await _jwtTokenService.GeneratePortalTokensAsync(employee, null, cancellationToken);
        return AuthResponse.MapToResponse(token);
    }

    private static bool IsBcryptHash(string? stored) =>
        !string.IsNullOrWhiteSpace(stored) &&
        (stored.StartsWith("$2a$") || stored.StartsWith("$2b$") || stored.StartsWith("$2y$"));
}
