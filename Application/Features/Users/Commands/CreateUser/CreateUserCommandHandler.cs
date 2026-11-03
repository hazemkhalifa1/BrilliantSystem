using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Users.Dtos;
using BrilliantSystem.Application.Features.Users.Queries.GetUsers;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, bool>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateUserCommandHandler> _logger;

    public CreateUserCommandHandler(
        UserManager<ApplicationUser> userManager,
        IUnitOfWork unitOfWork,
        ILogger<CreateUserCommandHandler> logger)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);
        if (employee is null)
        {
            _logger.LogWarning("Employee With Id :{EmployeeId} Not Found", request.EmployeeId);
            throw new KeyNotFoundException($"Employee With Id :{request.EmployeeId} Not Found");
        }
        var email = employee.Email.Trim();

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            throw new ConflictException($"A user with email '{email}' already exists.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FullName = employee.Name.Trim(),
            PhoneNumber = employee.PersonalPhoneNumber?.Trim(),
            EmployeeId = request.EmployeeId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };
        employee.ApplicationUserId = user.Id;
        _unitOfWork.Repository<Employee>().Update(employee);
        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            throw new ConflictException(string.Join("; ", createResult.Errors.Select(e => e.Description)));
        }

        await _userManager.AddToRolesAsync(user, request.Roles);

        return true;
    }
}