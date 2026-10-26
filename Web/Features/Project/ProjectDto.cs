namespace BrilliantSystem.Web.Models;

public class ProjectDto
{
    public Guid Id { get; set; }
    public int ProjectNum { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public List<ProjectFileDto> ProjectFiles { get; set; } = new();
}

/// <summary>
/// Mirrors Application.Features.Projects.Dtos.ProjectFileDto.
/// </summary>
public class ProjectFileDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

/// <summary>
/// A file queued for upload (stream borrowed from an IBrowserFile).
/// </summary>
public sealed record ProjectUploadFile(string FileName, string ContentType, Stream Content);

/// <summary>
/// Body of POST api/Projects and PUT api/Projects/{id}.
/// </summary>
public class ProjectSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
}

/// <summary>
/// Mirrors Application.Features.Common.Dtos.ItemNameDto (GET api/Projects/names).
/// </summary>
public class ProjectNameDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ProjectNum { get; set; }
}