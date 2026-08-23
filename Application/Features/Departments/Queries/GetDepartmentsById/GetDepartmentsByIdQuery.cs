using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Departments.Dtos;

namespace BrilliantSystem.Application.Features.Departments.Queries.GetDepartmentsById
{
    public record GetDepartmentsByIdQuery(Guid Id) : IQuery<DepartmentDto>;
}
