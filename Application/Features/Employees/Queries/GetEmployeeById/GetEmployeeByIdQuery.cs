using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeById
{
    public record GetEmployeeByIdQuery(Guid Id, DateOnly from, DateOnly? to) : IQuery<EmployeeProfileDto>;
}
