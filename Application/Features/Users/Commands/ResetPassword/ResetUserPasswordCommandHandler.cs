using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Users.Commands.ResetPassword;

public sealed class ResetUserPasswordCommandHandler : ICommandHandler<ResetUserPasswordCommand, Unit>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ResetUserPasswordCommandHandler(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    public async Task<Unit> Handle(ResetUserPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.Id.ToString());
        if (user is null)
        {
            throw new NotFoundException(nameof(ApplicationUser), request.Id);
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);
        if (!result.Succeeded)
        {
            throw new ConflictException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        return Unit.Value;
    }
}