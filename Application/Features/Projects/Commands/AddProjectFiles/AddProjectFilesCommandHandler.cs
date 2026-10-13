using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Projects.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Projects.Commands;

public sealed class AddProjectFilesCommandHandler : ICommandHandler<AddProjectFilesCommand, ProjectResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AddProjectFilesCommandHandler> _logger;

    public AddProjectFilesCommandHandler(IUnitOfWork unitOfWork, ILogger<AddProjectFilesCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ProjectResponse> Handle(AddProjectFilesCommand request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.Repository<Project>()
            .Query(p => p.Id == request.ProjectId)
            .SingleOrDefaultAsync(cancellationToken);

        if (project is null)
        {
            _logger.LogWarning("Add files failed: project {ProjectId} not found.", request.ProjectId);
            throw new NotFoundException($"Project with id : {request.ProjectId} is not found");
        }

        foreach (var file in request.Files)
        {
            project.ProjectFiles.Add(new ProjectFile
            {
                FileName = file.FileName,
                FilePath = file.FilePath,
            });
        }

        _unitOfWork.Repository<Project>().Update(project);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return await _unitOfWork.Repository<Project>()
            .Query(p => p.Id == project.Id)
            .AsNoTracking()
            .Select(ProjectResponse.MapToResponse)
            .FirstAsync(cancellationToken);
    }
}
