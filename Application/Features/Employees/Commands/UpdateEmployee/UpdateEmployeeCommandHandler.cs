using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Employees.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommandHandler : IQueryHandler<UpdateEmployeeCommand, EmployeeDto>
    {
        private readonly ILogger<UpdateEmployeeCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;


        public UpdateEmployeeCommandHandler(ILogger<UpdateEmployeeCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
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
                    _logger.LogError("Account for Employee with id : {id} is not found", request.Id);
                    throw new NotFoundException($"Account for Employee with id : {request.Id} is not found");
                }
                else
                {
                    employeeAcc.Name = request.Name;
                }
            }

            if (!string.IsNullOrEmpty(request.Password))
            {
                oldEntity.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);
            }

            UpdateEmployeeCommand.ToEntity(request, ref oldEntity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            // SaveChanges returns the number of rows actually changed. For an
            // update loaded through a tracked query, 0 rows means the submitted
            // values are identical to the current record (idempotent save),
            // which is a legitimate success, not a failure.
            if (result < 0)
            {
                _logger.LogError("Failed to Update Employee");
                throw new Exception("Failed to Update Employee");
            }

            return EmployeeDto.FromEntity(oldEntity);
        }
    }
}
