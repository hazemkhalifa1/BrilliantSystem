using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Users.Commands.DeleteUser;

public sealed class DeleteUserCommandHandler : ICommandHandler<DeleteUserCommand, Unit>
{
    private const string SeedAdminEmail = "admin@brilliant-eng.com";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUserCommandHandler(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
    }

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

        var employee = await _unitOfWork.Repository<Employee>()
            .Query(e => e.ApplicationUserId == user.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (employee is null)
            throw new NotFoundException(nameof(Employee), user.EmployeeId);

        employee.ApplicationUserId = null;

        await _unitOfWork.CompleteAsync(cancellationToken);

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            throw new ConflictException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        return Unit.Value;
    }
}
