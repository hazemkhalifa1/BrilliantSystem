using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Workflows.Dtos;

namespace BrilliantSystem.Application.Features.Workflows.Queries.GetWorkflowById
{
    public record GetWorkflowByIdQuery(Guid Id) : IQuery<WorkflowDto>;
}
