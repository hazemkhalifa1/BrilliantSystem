using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Queries.GetAllEmployeeHiringDocs
{
    public record GetAllEmployeeHiringDocsQuery : IQuery<PagedResult<EmployeeHiringDocDto>>
    {
        public Guid? EmployeeId { get; set; }
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
