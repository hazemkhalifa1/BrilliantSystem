using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Projects.Commands;
using BrilliantSystem.Application.Features.SalesDatas.Commands.AddSalesDataFiles;
using BrilliantSystem.Application.Features.SalesDatas.Commands.CreateSalesData;
using BrilliantSystem.Application.Features.SalesDatas.Commands.DeleteSalesData;
using BrilliantSystem.Application.Features.SalesDatas.Commands.DeleteSalesDataFile;
using BrilliantSystem.Application.Features.SalesDatas.Commands.UpdateSalesData;
using BrilliantSystem.Application.Features.SalesDatas.Dtos;
using BrilliantSystem.Application.Features.SalesDatas.Queries.GetAllSalesData;
using BrilliantSystem.Application.Features.SalesDatas.Queries.GetSalesDataById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class SalesDataController : BaseAPIController
    {
        private readonly IWebHostEnvironment _env;

        public SalesDataController(IWebHostEnvironment env) => _env = env;

        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.SalesData.View)]
        [ProducesResponseType(typeof(ApiResponse<SalesDataDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<SalesDataDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSalesDataByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<SalesDataDto>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.SalesData.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<SalesDataDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<SalesDataDto>>>> GetAll(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllSalesDataQuery
                {
                    Search = search ?? string.Empty,
                    Page = page,
                    PageSize = pageSize
                },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<SalesDataDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.SalesData.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateSalesDataCommand command,
            CancellationToken cancellationToken)
        {
            if (CurrentUserId == Guid.Empty)
                return Unauthorized(ApiResponse<bool>.FailureResult("Unable to resolve the current user."));

            command.CreatedById = CurrentUserId;

            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Sales data created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.SalesData.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromBody] UpdateSalesDataCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Sales data updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.SalesData.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteSalesDataCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Sales data deleted."));
        }

        [HttpPost("{id:guid}/files")]
        [Authorize(Policy = Permissions.SalesData.Update)]
        [RequestSizeLimit(52_428_800)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> UploadFiles(
            Guid id,
            List<IFormFile> files,
            CancellationToken cancellationToken)
        {
            if (files is null || files.Count == 0)
                return BadRequest(ApiResponse<bool>.FailureResult("No files were provided."));

            // Fail fast (404) before writing anything to disk.
            await Mediator.Send(new GetSalesDataByIdQuery(id), cancellationToken);

            var root = Path.Combine(_env.ContentRootPath, "uploads", "salesdata", id.ToString());
            Directory.CreateDirectory(root);

            var inputs = new List<ProjectFileInput>();
            foreach (var file in files)
            {
                if (file.Length <= 0) continue;

                var originalName = Path.GetFileName(file.FileName);
                var stored = $"{Guid.NewGuid():N}{Path.GetExtension(originalName)}";
                var fullPath = Path.Combine(root, stored);

                await using (var stream = System.IO.File.Create(fullPath))
                    await file.CopyToAsync(stream, cancellationToken);

                inputs.Add(new ProjectFileInput
                {
                    FileName = originalName,
                    FilePath = $"uploads/salesdata/{id}/{stored}",
                });
            }

            if (inputs.Count == 0)
                return BadRequest(ApiResponse<bool>.FailureResult("No files were provided."));

            var result = await Mediator.Send(
                new AddSalesDataFilesCommand { SalesDataId = id, Files = inputs },
                cancellationToken);

            return Ok(ApiResponse<bool>.SuccessResult(result, "Files uploaded."));
        }

        [HttpDelete("{id:guid}/files/{fileId:int}")]
        [Authorize(Policy = Permissions.SalesData.Update)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> DeleteFile(Guid id, int fileId, CancellationToken cancellationToken)
        {
            var path = await Mediator.Send(
                new DeleteSalesDataFileCommand { SalesDataId = id, FileId = fileId },
                cancellationToken);

            if (!string.IsNullOrWhiteSpace(path))
            {
                var fullPath = Path.Combine(_env.ContentRootPath, path.Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(fullPath))
                {
                    try { System.IO.File.Delete(fullPath); }
                    catch { /* metadata already removed; a stale file is harmless */ }
                }
            }

            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "File removed."));
        }
    }
}
