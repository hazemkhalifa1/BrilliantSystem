using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeNamesByDepartmentName
{
    public record GetEmployeeNamesByDepartmentNameQuery(string? DepartmentName) : IQuery<List<EmployeeNameDto>>;
}
