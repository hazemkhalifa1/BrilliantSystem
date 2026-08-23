using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Departments.Dtos;

namespace BrilliantSystem.Application.Features.Departments.Queries.GetAllDepartment
{
    public record GetAllDepartmentsQuery : IQuery<List<DepartmentDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
