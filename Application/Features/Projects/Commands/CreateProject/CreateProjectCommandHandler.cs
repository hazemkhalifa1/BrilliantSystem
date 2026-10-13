using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Projects.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Projects.Commands;

public sealed class CreateProjectCommandHandler : ICommandHandler<CreateProjectCommand, ProjectResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateProjectCommandHandler> _logger;

    public CreateProjectCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateProjectCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ProjectResponse> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var customerExists = await _unitOfWork.Repository<Customer>()
            .ExistsAsync(c => c.Id == request.CustomerId, cancellationToken);
        if (!customerExists)
        {
            _logger.LogWarning("Project creation failed: customer {CustomerId} not found.", request.CustomerId);
            throw new NotFoundException($"Customer with id : {request.CustomerId} not found");
        }

        var hasDuplicateName = await _unitOfWork.Repository<Project>()
            .ExistsAsync(p => p.Name == request.Name, cancellationToken);
        if (hasDuplicateName)
        {
            _logger.LogWarning("Attempted to create a project with a duplicate name.");
            throw new ConflictException($"A project with name '{request.Name}' already exists.");
        }

        var project = new Project
        {
            ProjectNum = await NextProjectNumAsync(cancellationToken),
            Name = request.Name,
            Description = request.Description ?? string.Empty,
            CustomerId = request.CustomerId,
        };

        await _unitOfWork.Repository<Project>().AddAsync(project, cancellationToken);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return await _unitOfWork.Repository<Project>()
            .Query(p => p.Id == project.Id)
            .AsNoTracking()
            .Select(ProjectResponse.MapToResponse)
            .FirstAsync(cancellationToken);
    }

    private async Task<int> NextProjectNumAsync(CancellationToken cancellationToken)
    {
        var maxNum = await _unitOfWork.Repository<Project>()
            .Query()
            .MaxAsync(p => (int?)p.ProjectNum, cancellationToken);
        return (maxNum ?? 0) + 1;
    }
}