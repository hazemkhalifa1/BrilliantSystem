using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeFile
{
    /// <summary>
    /// Resolves the stored path of one file from the employee
    /// Custodies / Permissions / Warning lists.
    /// </summary>
    public class GetEmployeeFileQueryHandler : IQueryHandler<GetEmployeeFileQuery, string>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetEmployeeFileQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<string> Handle(GetEmployeeFileQuery request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<Employee>()
                .Query(e => e.Id == request.EmployeeId)
                .AsNoTracking()
                .Select(e => new
                {
                    e.EmployeeCustodies,
                    e.EmployeePermissions,
                    e.EmployeeWarning
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (employee is null)
                throw new Exception("Employee Not Found");

            var list = request.Field switch
            {
                EmployeeFileField.Custodies => employee.EmployeeCustodies,
                EmployeeFileField.Permissions => employee.EmployeePermissions,
                EmployeeFileField.Warning => employee.EmployeeWarning,
                _ => null
            };

            if (list is null || request.Index < 0 || request.Index >= list.Count)
                throw new Exception("File not found.");

            return list[request.Index];
        }
    }
}
