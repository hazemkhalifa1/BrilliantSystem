using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetAllEmployees
{
    public record GetAllEmployeesQuery : IQuery<PagedResult<EmployeeDto>>
    {
        public string? Search { get; set; }
        public DateOnly from { get; set; }
        public DateOnly? to { get; set; }
        public Guid? DepartmentId { get; set; }
        public EmployeeType? EmployeeType { get; set; } = null;
        public EmployeeStatus? Status { get; set; }
        /// <summary>true = hiring documents completed, false = missing documents, null = all.</summary>
        public bool? DocumentStatus { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; }
    }
}
