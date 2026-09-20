using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Employees.Commands.CreateEmployee
{
    public class CreateEmployeeCommandHandler : IQueryHandler<CreateEmployeeCommand, EmployeeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAccountService _accountService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<CreateEmployeeCommandHandler> _logger;

        public CreateEmployeeCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateEmployeeCommandHandler> logger, IAccountService accountService, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _accountService = accountService;
            _userManager = userManager;
        }

        public async Task<EmployeeDto> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateEmployeeCommand.ToEntity(request);

            entity.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);

            entity.AccountId = await _accountService.CreateAccountAsync(711, entity.Name, 4, true, AccountType.Assets, cancellationToken);

            await _unitOfWork.Repository<Employee>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating Employee Failed");
                throw new Exception("Failed to create Employee");
            }

            return EmployeeDto.FromEntity(entity);
        }
    }
}
