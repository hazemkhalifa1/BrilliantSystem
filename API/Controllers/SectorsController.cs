using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Sectors.Commands.CreateSector;
using BrilliantSystem.Application.Features.Sectors.Commands.DeleteSector;
using BrilliantSystem.Application.Features.Sectors.Commands.UpdateSector;
using BrilliantSystem.Application.Features.Sectors.DTOs;
using BrilliantSystem.Application.Features.Sectors.Queries.GetAllSectors;
using BrilliantSystem.Application.Features.Sectors.Queries.GetSectorById;
using BrilliantSystem.Application.Features.Sectors.Queries.GetSectorsNames;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class SectorsController : BaseAPIController
    {
        [HttpGet("names")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetNames(
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetSectorsNamesQuery(search), cancellationToken);
            return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Products.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<SectorDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<SectorDto>>>> GetCategories(
            [FromQuery] Guid? brandId = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllSectorsQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<SectorDto>>.SuccessResult(result));
        }

        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Products.View)]
        [ProducesResponseType(typeof(ApiResponse<SectorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<SectorDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSectorByIdQuery { Id = id }, cancellationToken);
            return Ok(ApiResponse<SectorDto>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Products.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateSectorCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Category created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Products.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromBody] UpdateSectorCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Category updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Products.Delete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteSectorCommand { Id = id }, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Category deleted."));
        }
    }
}
