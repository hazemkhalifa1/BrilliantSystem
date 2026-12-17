using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeNamesByDepartmentName
{
    public record GetEmployeeNamesByDepartmentNameQuery(string? DepartmentName, EmployeeType? EmployeeType = null) : IQuery<List<EmployeeNameDto>>;
}
