using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Projects.Responses;

namespace BrilliantSystem.Application.Features.Projects.Queries;

public record GetProjectsQuery : IQuery<PagedResult<ProjectResponse>>
{
    public string? Search { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}