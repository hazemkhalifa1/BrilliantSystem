using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Employees.Commands.UploadEmployeeFile
{
    /// <summary>
    /// Uploads a file (custody / permission / warning document) for an employee
    /// and appends its stored path to the matching list on the Employee entity.
    /// </summary>
    public class UploadEmployeeFileCommandHandler : IQueryHandler<UploadEmployeeFileCommand, EmployeeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UploadEmployeeFileCommandHandler> _logger;

        public UploadEmployeeFileCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<UploadEmployeeFileCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<EmployeeDto> Handle(UploadEmployeeFileCommand request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<Employee>()
                .Query(e => e.Id == request.EmployeeId)
                .FirstOrDefaultAsync(cancellationToken);

            if (employee is null)
                throw new Exception("Employee Not Found");

            var filePath = DocumentSetting.UploadFile(request.File, "employee-files");

            switch (request.Field)
            {
                case EmployeeFileField.Custodies:
                    employee.EmployeeCustodies ??= new List<string>();
                    employee.EmployeeCustodies.Add(filePath);
                    break;
                case EmployeeFileField.Permissions:
                    employee.EmployeePermissions ??= new List<string>();
                    employee.EmployeePermissions.Add(filePath);
                    break;
                case EmployeeFileField.Warning:
                    employee.EmployeeWarning ??= new List<string>();
                    employee.EmployeeWarning.Add(filePath);
                    break;
                default:
                    throw new Exception("Unknown file field.");
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            _logger.LogInformation("Employee {EmployeeId}: {Field} file uploaded ({Path}).", request.EmployeeId, request.Field, filePath);

            return EmployeeDto.FromEntity(employee);
        }
    }
}
