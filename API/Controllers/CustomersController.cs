using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Customers.Commands;
using BrilliantSystem.Application.Features.Customers.Queries;
using BrilliantSystem.Application.Features.Customers.Queries.GetCustomerNames;
using BrilliantSystem.Application.Features.Customers.Responses;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers;

public class CustomersController : BaseAPIController
{

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Permissions.Customers.View)]
    [ProducesResponseType(typeof(ApiResponse<CustomerDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CustomerDetailsDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetCustomerByIdQuery { Id = id }, cancellationToken);
        return Ok(ApiResponse<CustomerDetailsDto>.SuccessResult(result));
    }


    [HttpGet("names")]
    [Authorize(Policy = Permissions.Customers.View)]
    [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetNames(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetCustomerNamesQuery(), cancellationToken);
        return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Customers.View)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CustomerResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<CustomerResponse>>>> GetCustomers(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetCustomersQuery { Search = search, Page = page, PageSize = pageSize },
            cancellationToken);

        return Ok(ApiResponse<PagedResult<CustomerResponse>>.SuccessResult(result));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Customers.Create)]
    [ProducesResponseType(typeof(ApiResponse<CustomerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<CustomerResponse>>> Create(
        [FromBody] CreateCustomerCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<CustomerResponse>.SuccessResult(result, "Customer created."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Customers.Update)]
    [ProducesResponseType(typeof(ApiResponse<CustomerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<CustomerResponse>>> Update(
        Guid id,
        [FromBody] UpdateCustomerCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<CustomerResponse>.SuccessResult(result, "Customer updated."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Customers.Delete)]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteCustomerCommand { Id = id }, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Customer deleted."));
    }
}
