using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Workflows.Dtos;

namespace BrilliantSystem.Application.Features.Workflows.Queries.GetAllWorkflows
{
    public record GetAllWorkflowsQuery : IQuery<PagedResult<WorkflowDto>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string? Search { get; set; }
    }
}
