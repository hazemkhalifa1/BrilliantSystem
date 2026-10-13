using BrilliantSystem.Web.Models;
using System.Net.Http.Headers;

namespace BrilliantSystem.Web.Services;

public class ProjectService(ApiClient api)
{
    /// <summary>Origin (scheme://host:port) of the API, used to build absolute file URLs.</summary>
    public string FileOrigin => api.FileOrigin;

    public Task<PagedDto<ProjectDto>?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<ProjectDto>>($"Projects?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<ProjectDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<ProjectDto>($"Projects/{id}", ct);

    /// <summary>
    /// Lightweight Id + Name list (GET api/Projects/names) for dropdowns.
    /// Route: GET api/Projects/names -> ProjectsController.GetNames
    /// </summary>
    public Task<List<ProjectNameDto>?> GetNamesAsync(CancellationToken ct = default)
        => api.GetAsync<List<ProjectNameDto>>("Projects/names", ct);

    public Task<ProjectDto?> CreateAsync(ProjectSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<ProjectSaveRequest, ProjectDto>("Projects", req, ct);

    public Task<ProjectDto?> UpdateAsync(Guid id, ProjectSaveRequest req, CancellationToken ct = default)
        => api.PutAsync<ProjectSaveRequest, ProjectDto>($"Projects/{id}", req, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Projects/{id}", ct);

    /// <summary>Uploads one or more attachments to an existing project.</summary>
    public Task<ProjectDto?> AddFilesAsync(Guid id, IReadOnlyList<ProjectUploadFile> files, CancellationToken ct = default)
    {
        var form = new MultipartFormDataContent();
        foreach (var f in files)
        {
            var part = new StreamContent(f.Content);
            if (!string.IsNullOrWhiteSpace(f.ContentType))
                part.Headers.ContentType = new MediaTypeHeaderValue(f.ContentType);
            form.Add(part, "files", f.FileName);
        }
        return api.PostMultipartAsync<ProjectDto>(HttpMethod.Post, $"Projects/{id}/files", form, ct);
    }

    /// <summary>Deletes a single attachment from a project.</summary>
    public Task DeleteFileAsync(Guid id, int fileId, CancellationToken ct = default)
        => api.DeleteAsync($"Projects/{id}/files/{fileId}", ct);
}