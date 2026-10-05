using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Users.Dtos;
using BrilliantSystem.Application.Features.Users.Queries.GetUsers;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, UserDto>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public UpdateUserCommandHandler(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.Id.ToString());
        if (user is null)
        {
            throw new NotFoundException(nameof(ApplicationUser), request.Id);
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        var requestedRoles = (await RequestedExistingRoles(request.Roles)).ToList();
        var isSelf = request.CurrentUserId == user.Id;

        // You cannot deactivate your own account (that would lock you out).
        if (isSelf && !request.IsActive)
        {
            throw new ConflictException("You cannot deactivate your own account.");
        }

        // You cannot drop the Admin role from your own account.
        if (isSelf && currentRoles.Contains(global::BrilliantSystem.Domain.Common.Roles.Admin, StringComparer.OrdinalIgnoreCase)
                   && !requestedRoles.Contains(global::BrilliantSystem.Domain.Common.Roles.Admin, StringComparer.OrdinalIgnoreCase))
        {
            throw new ConflictException("You cannot remove the Admin role from your own account.");
        }
        if (request.EmployeeId.HasValue)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId.Value, cancellationToken);
            if (employee is not null)
            {
                user.EmployeeId = employee.Id;
                employee.ApplicationUserId = user.Id;
            }
        }

        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.PhoneNumber = request.PhoneNumber?.Trim();
        user.IsActive = request.IsActive;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            throw new ConflictException(string.Join("; ", updateResult.Errors.Select(e => e.Description)));
        }

        await _unitOfWork.CompleteAsync(cancellationToken);

        // Reconcile role membership with the requested set.
        foreach (var roleName in requestedRoles.Where(r => !currentRoles.Contains(r, StringComparer.OrdinalIgnoreCase)))
        {
            await _userManager.AddToRoleAsync(user, roleName);
        }
        foreach (var roleName in currentRoles.Where(r => !requestedRoles.Contains(r, StringComparer.OrdinalIgnoreCase)))
        {
            await _userManager.RemoveFromRoleAsync(user, roleName);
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