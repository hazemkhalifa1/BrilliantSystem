using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Employees.Commands.DeleteEmployee
{
    public class DeleteEmployeeCommandHandler : IQueryHandler<DeleteEmployeeCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<DeleteEmployeeCommandHandler> _logger;

        public DeleteEmployeeCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteEmployeeCommandHandler> logger, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<Employee>()
                .Query(e => e.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (employee is null)
            {
                _logger.LogError("Employee With Id {Id} Not Found", request.Id);
                throw new NotFoundException("Employee is not found");
            }

            if (employee.ApplicationUserId is not null)
            {
                var appUser = await _userManager.FindByIdAsync(employee.ApplicationUserId.ToString());
                if (appUser is not null)
                {
                    await _userManager.DeleteAsync(appUser);
                }
            }

            _unitOfWork.Repository<Employee>().Delete(employee);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to delete Employee");
                throw new Exception("Failed to delete Employee");
            }

            return true;
        }
    }
}
