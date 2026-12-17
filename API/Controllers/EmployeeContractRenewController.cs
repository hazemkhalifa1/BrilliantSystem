using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.CreateContractRenew;
using BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.DeleteContractRenew;
using BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.UpdateContractRenew;
using BrilliantSystem.Application.Features.EmployeeContractRenews.Dtos;
using BrilliantSystem.Application.Features.EmployeeContractRenews.Queries.GetAllContractRenews;
using BrilliantSystem.Application.Features.EmployeeContractRenews.Queries.GetContractRenewById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    /// <summary>
    /// Employee contract renewals (the yearly contract renewal record plus the
    /// signed renewal document). Kept in its own controller so the employee
    /// aggregate does not grow a second set of CRUD endpoints.
    /// </summary>
    public class EmployeeContractRenewController : BaseAPIController
    {
        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ContractRenewDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<ContractRenewDto>>>> GetAll(
            [FromQuery] Guid? employeeId = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50,
            CancellationToken cancellationToken = default)
        {
            if (!HasAnyPermission(Permissions.Employees.View, Permissions.ProjectEmployees.View))
                return Forbid();

            var result = await Mediator.Send(
                new GetAllContractRenewsQuery
                {
                    EmployeeId = employeeId,
                    Search = search,
                    Page = page,
                    PageSize = pageSize
                },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<ContractRenewDto>>.SuccessResult(result));
        }

        [HttpGet("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<ContractRenewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ContractRenewDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.Employees.View, Permissions.ProjectEmployees.View))
                return Forbid();

            var result = await Mediator.Send(new GetContractRenewByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<ContractRenewDto>.SuccessResult(result));
        }

        [HttpGet("{id:guid}/file")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFile(Guid id, CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.Employees.View, Permissions.ProjectEmployees.View))
                return Forbid();

            var renew = await Mediator.Send(new GetContractRenewByIdQuery(id), cancellationToken);

            if (string.IsNullOrWhiteSpace(renew.RenewContractFilePath)
                || !System.IO.File.Exists(renew.RenewContractFilePath))
                return NotFound(ApiResponse<object>.FailureResult("File not found on server."));

            var stream = new FileStream(renew.RenewContractFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var contentType = Path.GetExtension(renew.RenewContractFilePath).ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };
            return File(stream, contentType);
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromForm] CreateContractRenewCommand command,
            CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.Employees.Create, Permissions.ProjectEmployees.Create))
                return Forbid();

            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Contract renewal created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromForm] UpdateContractRenewCommand command,
            CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.Employees.Update, Permissions.ProjectEmployees.Update))
                return Forbid();

            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Contract renewal updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.Employees.Delete, Permissions.ProjectEmployees.Delete))
                return Forbid();

            await Mediator.Send(new DeleteContractRenewCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Contract renewal deleted."));
        }
    }
}
