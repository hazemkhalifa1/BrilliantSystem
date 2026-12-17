using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeNamesByDepartmentName
{
    public class GetEmployeeNamesByDepartmentNameQueryHandler : IQueryHandler<GetEmployeeNamesByDepartmentNameQuery, List<EmployeeNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetEmployeeNamesByDepartmentNameQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<List<EmployeeNameDto>> Handle(GetEmployeeNamesByDepartmentNameQuery request, CancellationToken cancellationToken)
        {
            var EmployeesNames = _unitOfWork.Repository<Employee>().Query(e => e.Status != EmployeeStatus.Terminated
                    && (string.IsNullOrEmpty(request.DepartmentName) || e.Department.Name == request.DepartmentName)
                    && (!request.EmployeeType.HasValue || e.EmployeeType == request.EmployeeType.Value))
                .Select(e => new EmployeeNameDto { Id = e.Id, Name = e.Name, DepartmentName = e.Department.Name })
                .OrderBy(e => e.Name)
                .ToListAsync(cancellationToken);

            return EmployeesNames;
        }
    }
}
