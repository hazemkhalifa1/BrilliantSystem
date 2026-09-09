using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Users.Commands.DeleteUser;

public sealed class DeleteUserCommandHandler : ICommandHandler<DeleteUserCommand, Unit>
{
    private const string SeedAdminEmail = "admin@brilliant-eng.com";

    private readonly UserManager<ApplicationUser> _userManager;

    public DeleteUserCommandHandler(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.Id.ToString());
        if (user is null)
        {
            throw new NotFoundException(nameof(ApplicationUser), request.Id);
        }

        if (request.CurrentUserId == user.Id)
        {
            throw new ConflictException("You cannot delete your own account.");
        }

        if (string.Equals(user.Email?.Trim(), SeedAdminEmail, StringComparison.OrdinalIgnoreCase))
        {
            throw new ConflictException("The built-in system administrator account cannot be deleted.");
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            throw new ConflictException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        return Unit.Value;
    }
}