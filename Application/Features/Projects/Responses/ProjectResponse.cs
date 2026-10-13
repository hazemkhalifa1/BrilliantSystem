using System.Linq.Expressions;
using BrilliantSystem.Application.Features.Projects.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.Projects.Responses;

public class ProjectResponse
{
    public Guid Id { get; set; }

    public int ProjectNum { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public List<ProjectFileDto> ProjectFiles { get; set; } = new();

    public static Expression<Func<Project, ProjectResponse>> MapToResponse =>
        p => new ProjectResponse
        {
            Id = p.Id,
            ProjectNum = p.ProjectNum,
            Name = p.Name,
            Description = p.Description,
            CustomerId = p.CustomerId,
            CustomerName = p.Customer.Name,
            ProjectFiles = p.ProjectFiles
                .Select(f => new ProjectFileDto
                {
                    Id = f.Id,
                    FileName = f.FileName,
                    Url = "/" + f.FilePath,
                })
                .ToList(),
        };
}
