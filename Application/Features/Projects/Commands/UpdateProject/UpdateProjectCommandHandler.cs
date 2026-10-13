using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Projects.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Projects.Commands;

public sealed class UpdateProjectCommandHandler : ICommandHandler<UpdateProjectCommand, ProjectResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateProjectCommandHandler> _logger;

    public UpdateProjectCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateProjectCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ProjectResponse> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.Repository<Project>()
                .Query(p => p.Id == request.Id)
                .SingleOrDefaultAsync(cancellationToken);
        if (project is null)
        {
            _logger.LogError("Project with id : {id} is not found", request.Id);
            throw new NotFoundException($"Project with id : {request.Id} is not found");
        }

        var customerExists = await _unitOfWork.Repository<Customer>()
            .ExistsAsync(c => c.Id == request.CustomerId, cancellationToken);
        if (!customerExists)
        {
            _logger.LogWarning("Project update failed: customer {CustomerId} not found.", request.CustomerId);
            throw new NotFoundException($"Customer with id : {request.CustomerId} not found");
        }

        var hasDuplicateName = await _unitOfWork.Repository<Project>()
            .ExistsAsync(p => p.Name == request.Name && p.Id != request.Id, cancellationToken);
        if (hasDuplicateName)
        {
            _logger.LogWarning("Attempted to update a project with a duplicate name.");
            throw new ConflictException($"A project with name '{request.Name}' already exists.");
        }

        project.Name = request.Name;
        project.Description = request.Description ?? string.Empty;
        project.CustomerId = request.CustomerId;

        _unitOfWork.Repository<Project>().Update(project);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return await _unitOfWork.Repository<Project>()
            .Query(p => p.Id == project.Id)
            .AsNoTracking()
            .Select(ProjectResponse.MapToResponse)
            .FirstAsync(cancellationToken);
    }
}