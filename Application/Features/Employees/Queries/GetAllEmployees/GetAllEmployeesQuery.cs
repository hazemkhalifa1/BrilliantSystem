using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetAllEmployees
{
    public record GetAllEmployeesQuery : IQuery<List<EmployeeDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
