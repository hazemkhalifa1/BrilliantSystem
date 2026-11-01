using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Workflows.Commands.CreateWorkflow;
using BrilliantSystem.Application.Features.Workflows.Commands.UpdateWorkflow;
using BrilliantSystem.Application.Features.Workflows.Dtos;
using BrilliantSystem.Application.Features.Workflows.Queries.GetAllWorkflows;
using BrilliantSystem.Application.Features.Workflows.Queries.GetWorkflowById;
using BrilliantSystem.Application.Features.Workflows.Queries.GetWorkflowsCount;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace BrilliantSystem.Api.Controllers
{
    public class WorkflowController : BaseAPIController
    {

        [HttpPost]
        [Authorize(Policy = Permissions.Workflows.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> CreateWorkflow(
            [FromBody] CreateWorkflowCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Workflow created."));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Workflows.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<WorkflowDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<WorkflowDto>>>> GetWorkflows(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllWorkflowsQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<WorkflowDto>>.SuccessResult(result));
        }

        [HttpGet("count")]
        [Authorize(Policy = Permissions.Workflows.View)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<int>>> GetWorkflowsCount(
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetWorkflowsCountQuery(), cancellationToken);
            return Ok(ApiResponse<int>.SuccessResult(result));
        }

        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Workflows.View)]
        [ProducesResponseType(typeof(ApiResponse<WorkflowDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<WorkflowDto>>> GetWorkflowById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetWorkflowByIdQuery(id),
                cancellationToken);

            return Ok(ApiResponse<WorkflowDto>.SuccessResult(result));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Workflows.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateWorkflow(
            [FromRoute] Guid id,
            [FromBody] UpdateWorkflowCommand command,
            CancellationToken cancellationToken = default)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Workflow updated."));
        }
    }
}
