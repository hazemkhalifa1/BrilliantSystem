using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Departments.Dtos;

namespace BrilliantSystem.Application.Features.Departments.Queries.GetAllDepartment
{
    public record GetAllDepartmentsQuery : IQuery<PagedResult<DepartmentDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
