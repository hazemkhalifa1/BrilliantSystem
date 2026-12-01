using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Employees.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommandHandler : IQueryHandler<UpdateEmployeeCommand, EmployeeDto>
    {
        private readonly ILogger<UpdateEmployeeCommandHandler> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAccountService _accountService;
        private readonly IUnitOfWork _unitOfWork;


        public UpdateEmployeeCommandHandler(ILogger<UpdateEmployeeCommandHandler> logger, IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager, IAccountService accountService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _accountService = accountService;
        }

        public async Task<EmployeeDto> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<Employee>()
                .Query(e => e.Id == request.Id)
                .FirstOrDefaultAsync();

            if (oldEntity is null)
            {
                _logger.LogError("Employee With Id {Id} Not Found", request.Id);
                throw new NotFoundException("Employee is not found");
            }

            if (oldEntity.Name != request.Name)
            {
                var employeeAcc = await _unitOfWork.Repository<Account>().Query(a => a.Id == oldEntity.AccountId).FirstOrDefaultAsync(cancellationToken);
                if (employeeAcc is null)
                {
                    _logger.LogWarning("Account for Employee with id : {id} is not found", request.Id);
                    oldEntity.AccountId = await _accountService.CreateAccountAsync(711, request.Name, 4, true, AccountType.Assets, cancellationToken);

                }
                else
                {
                    employeeAcc.Name = request.Name;
                }
            }

            if (request.Email != oldEntity.Email && oldEntity.ApplicationUserId is not null)
            {
                var appUser = await _userManager.FindByIdAsync(oldEntity.ApplicationUserId.ToString());
                if (appUser is null) throw new KeyNotFoundException("Application user not found");
                appUser.Email = request.Email;
                await _userManager.UpdateNormalizedEmailAsync(appUser);
            }

            UpdateEmployeeCommand.ToEntity(request, ref oldEntity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result < 0)
            {
                _logger.LogError("Failed to Update Employee");
                throw new Exception("Failed to Update Employee");
            }

            return EmployeeDto.FromEntity(oldEntity);
        }
    }
}
