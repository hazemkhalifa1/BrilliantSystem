using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Projects.Commands;

public sealed class DeleteProjectCommandHandler : ICommandHandler<DeleteProjectCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteProjectCommandHandler> _logger;

    public DeleteProjectCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteProjectCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.Repository<Project>().GetByIdAsync(request.Id, cancellationToken);

        if (project is null)
        {
            _logger.LogWarning("Project with ID {ProjectId} not found.", request.Id);
            throw new NotFoundException(nameof(Project), request.Id);
        }

        _unitOfWork.Repository<Project>().Delete(project);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return true;
    }
}