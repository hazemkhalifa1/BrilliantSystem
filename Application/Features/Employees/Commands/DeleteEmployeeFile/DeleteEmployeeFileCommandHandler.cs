using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Employees.Commands.DeleteEmployeeFile
{
    /// <summary>
    /// Removes the file at the given index from one of the employee file lists
    /// (Custodies / Permissions / Warning) and deletes the physical file.
    /// </summary>
    public class DeleteEmployeeFileCommandHandler : IQueryHandler<DeleteEmployeeFileCommand, EmployeeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteEmployeeFileCommandHandler> _logger;

        public DeleteEmployeeFileCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeleteEmployeeFileCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<EmployeeDto> Handle(DeleteEmployeeFileCommand request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<Employee>()
                .Query(e => e.Id == request.EmployeeId)
                .FirstOrDefaultAsync(cancellationToken);

            if (employee is null)
                throw new Exception("Employee Not Found");

            var list = GetList(employee, request.Field)
                ?? throw new Exception("Unknown file field.");

            if (request.Index < 0 || request.Index >= list.Count)
                throw new Exception("File not found.");

            var filePath = list[request.Index];
            list.RemoveAt(request.Index);

            await _unitOfWork.CompleteAsync(cancellationToken);

            // Only delete the physical file after the DB change succeeded.
            if (!string.IsNullOrWhiteSpace(filePath))
                DocumentSetting.DeleteFile(filePath);

            _logger.LogInformation("Employee {EmployeeId}: {Field} file removed ({Path}).", request.EmployeeId, request.Field, filePath);
            return EmployeeDto.FromEntity(employee);
        }

        public static List<string>? GetList(Employee employee, EmployeeFileField field) => field switch
        {
            EmployeeFileField.Custodies => employee.EmployeeCustodies,
            EmployeeFileField.Permissions => employee.EmployeePermissions,
            EmployeeFileField.Warning => employee.EmployeeWarning,
            _ => null
        };
    }
}
