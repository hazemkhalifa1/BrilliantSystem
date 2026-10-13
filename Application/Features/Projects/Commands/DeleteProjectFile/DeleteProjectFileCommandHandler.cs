using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Projects.Commands;

public sealed class DeleteProjectFileCommandHandler : ICommandHandler<DeleteProjectFileCommand, string>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteProjectFileCommandHandler> _logger;

    public DeleteProjectFileCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteProjectFileCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<string> Handle(DeleteProjectFileCommand request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.Repository<Project>()
            .Query(p => p.Id == request.ProjectId)
            .SingleOrDefaultAsync(cancellationToken);

        if (project is null)
        {
            _logger.LogWarning("Delete file failed: project {ProjectId} not found.", request.ProjectId);
            throw new NotFoundException($"Project with id : {request.ProjectId} is not found");
        }

        var file = project.ProjectFiles.FirstOrDefault(f => f.Id == request.FileId);
        if (file is null)
        {
            _logger.LogWarning("Delete file failed: file {FileId} not found on project {ProjectId}.", request.FileId, request.ProjectId);
            throw new NotFoundException($"Project file with id : {request.FileId} is not found");
        }

        var path = file.FilePath;
        project.ProjectFiles.Remove(file);

        _unitOfWork.Repository<Project>().Update(project);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return path;
    }
}
