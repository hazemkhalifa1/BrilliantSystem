using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Projects.Commands;
using BrilliantSystem.Application.Features.Projects.Dtos;
using BrilliantSystem.Application.Features.Projects.Queries;
using BrilliantSystem.Application.Features.Projects.Queries.GetProjectNames;
using BrilliantSystem.Application.Features.Projects.Responses;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers;

public class ProjectsController : BaseAPIController
{
    private readonly IWebHostEnvironment _env;

    public ProjectsController(IWebHostEnvironment env) => _env = env;

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Permissions.Projects.View)]
    [ProducesResponseType(typeof(ApiResponse<ProjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProjectResponse>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProjectByIdQuery { Id = id }, cancellationToken);
        return Ok(ApiResponse<ProjectResponse>.SuccessResult(result));
    }

    [HttpGet("names")]
    [Authorize(Policy = Permissions.Projects.View)]
    [ProducesResponseType(typeof(ApiResponse<List<ProjectNameDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ProjectNameDto>>>> GetNames(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProjectNamesQuery(), cancellationToken);
        return Ok(ApiResponse<List<ProjectNameDto>>.SuccessResult(result));
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Projects.View)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ProjectResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<ProjectResponse>>>> GetProjects(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetProjectsQuery { Search = search, Page = page, PageSize = pageSize },
            cancellationToken);

        return Ok(ApiResponse<PagedResult<ProjectResponse>>.SuccessResult(result));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Projects.Create)]
    [ProducesResponseType(typeof(ApiResponse<ProjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProjectResponse>>> Create(
        [FromBody] CreateProjectCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<ProjectResponse>.SuccessResult(result, "Project created."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Projects.Update)]
    [ProducesResponseType(typeof(ApiResponse<ProjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProjectResponse>>> Update(
        Guid id,
        [FromBody] UpdateProjectCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<ProjectResponse>.SuccessResult(result, "Project updated."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Projects.Delete)]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteProjectCommand { Id = id }, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Project deleted."));
    }

    [HttpPost("{id:guid}/files")]
    [Authorize(Policy = Permissions.Projects.Update)]
    [RequestSizeLimit(52_428_800)]
    [ProducesResponseType(typeof(ApiResponse<ProjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProjectResponse>>> UploadFiles(
        Guid id,
        [FromForm] List<IFormFile> files,
        CancellationToken cancellationToken)
    {
        if (files is null || files.Count == 0)
            return BadRequest(ApiResponse<ProjectResponse>.FailureResult("No files were provided."));

        // Fail fast (404) before writing anything to disk.
        await Mediator.Send(new GetProjectByIdQuery { Id = id }, cancellationToken);

        var root = Path.Combine(_env.ContentRootPath, "uploads", "projects", id.ToString());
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
                FilePath = $"uploads/projects/{id}/{stored}",
            });
        }

        if (inputs.Count == 0)
            return BadRequest(ApiResponse<ProjectResponse>.FailureResult("No files were provided."));

        var result = await Mediator.Send(
            new AddProjectFilesCommand { ProjectId = id, Files = inputs },
            cancellationToken);

        return Ok(ApiResponse<ProjectResponse>.SuccessResult(result, "Files uploaded."));
    }

    [HttpDelete("{id:guid}/files/{fileId:int}")]
    [Authorize(Policy = Permissions.Projects.Update)]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> DeleteFile(Guid id, int fileId, CancellationToken cancellationToken)
    {
        var path = await Mediator.Send(
            new DeleteProjectFileCommand { ProjectId = id, FileId = fileId },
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