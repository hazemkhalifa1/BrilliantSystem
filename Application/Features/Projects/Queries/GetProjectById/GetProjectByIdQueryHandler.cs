using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Projects.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Projects.Queries;

public sealed class GetProjectByIdQueryHandler : IQueryHandler<GetProjectByIdQuery, ProjectResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetProjectByIdQueryHandler> _logger;

    public GetProjectByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetProjectByIdQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ProjectResponse> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.Repository<Project>()
                .Query(p => p.Id == request.Id)
                .AsNoTracking()
                .Select(ProjectResponse.MapToResponse)
                .FirstOrDefaultAsync(cancellationToken);

        if (project is null)
        {
            _logger.LogError("Project with id : {Id} not found", request.Id);
            throw new NotFoundException($"Project with id : {request.Id} not found");
        }

        return project;
    }
}