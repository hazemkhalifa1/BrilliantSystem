using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace BrilliantSystem.Application.Features.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, bool>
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

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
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

        var employees = await _unitOfWork.Repository<Employee>().Query(e => (e.Id == request.EmployeeId) || e.Id == user.EmployeeId).ToListAsync(cancellationToken);

        var oldEmployee = employees.FirstOrDefault(e => e.Id == user.EmployeeId);
        if (oldEmployee is null)
        {
            throw new NotFoundException(nameof(Employee), user.Id);
        }
        oldEmployee.ApplicationUserId = null;

        var newEmployee = employees.FirstOrDefault(e => e.Id == request.EmployeeId);
        if (newEmployee is null)
        {
            throw new NotFoundException(nameof(Employee), request.EmployeeId);
        }
        if (String.IsNullOrEmpty(newEmployee.Email))
        {
            var EmailValidation = new ValidationError
            {
                PropertyName = "Employee Email",
                ErrorMessage = $"{newEmployee.Name} Dosen't Have Email"
            };
            throw new ApiValidationExceptionResponse(HttpStatusCode.BadRequest, new List<ValidationError> { EmailValidation });
        }

        user.EmployeeId = newEmployee.Id;
        newEmployee.ApplicationUserId = user.Id;
        user.FullName = newEmployee.Name.Trim();
        user.PhoneNumber = newEmployee.PersonalPhoneNumber?.Trim();
        user.IsActive = request.IsActive;
        user.Email = newEmployee.Email;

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

        return true;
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