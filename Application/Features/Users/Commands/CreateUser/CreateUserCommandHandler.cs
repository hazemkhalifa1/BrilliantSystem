using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Users.Dtos;
using BrilliantSystem.Application.Features.Users.Queries.GetUsers;
using BrilliantSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, UserDto>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public CreateUserCommandHandler(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            throw new ConflictException($"A user with email '{email}' already exists.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            throw new ConflictException(string.Join("; ", createResult.Errors.Select(e => e.Description)));
        }

        foreach (var roleName in await RequestedExistingRoles(request.Roles))
        {
            await _userManager.AddToRoleAsync(user, roleName);
        }

        var roles = await _userManager.GetRolesAsync(user);
        return GetUsersQueryHandler.ToDto(user, roles);
    }

    private async Task<IEnumerable<string>> RequestedExistingRoles(IEnumerable<string> roleNames)
    {
        var result = new List<string>();
        foreach (var roleName in roleNames.Where(n => !string.IsNullOrWhiteSpace(n)).Select(n => n.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (await _roleManager.RoleExistsAsync(roleName))
            {
                result.Add(roleName);
            }
        }
        return result;
    }
}