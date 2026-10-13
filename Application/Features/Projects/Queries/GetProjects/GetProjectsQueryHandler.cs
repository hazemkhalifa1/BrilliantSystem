using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Projects.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Projects.Queries;

public sealed class GetProjectsQueryHandler : IQueryHandler<GetProjectsQuery, PagedResult<ProjectResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProjectsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<PagedResult<ProjectResponse>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<Project>().Query();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(p =>
                p.Name.Contains(search)
                || p.Description.Contains(search)
                || p.Customer.Name.Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var projects = await query
            .AsNoTracking()
            .OrderByDescending(p => p.ProjectNum)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(ProjectResponse.MapToResponse)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProjectResponse>
        {
            Items = projects,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}