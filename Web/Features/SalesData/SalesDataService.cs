using BrilliantSystem.Web.Models;
using System.Net.Http.Headers;

namespace BrilliantSystem.Web.Services;

public class SalesDataService(ApiClient api)
{
    public Task<PagedDto<SalesDataDto>?> GetAllAsync(
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
        => api.GetAsync<PagedDto<SalesDataDto>>(
            $"SalesData?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<SalesDataDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<SalesDataDto>($"SalesData/{id}", ct);

    public Task<bool?> CreateAsync(SalesDataSaveRequest request, CancellationToken ct = default)
        => api.PostAsync<SalesDataSaveRequest, bool?>("SalesData", request, ct);

    public Task<bool?> UpdateAsync(Guid id, SalesDataSaveRequest request, CancellationToken ct = default)
        => api.PutAsync<SalesDataSaveRequest, bool?>($"SalesData/{id}", request, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"SalesData/{id}", ct);

    /// <summary>Uploads one or more attachments to an existing sales data record.</summary>
    public Task<bool> AddFilesAsync(Guid id, IReadOnlyList<ProjectUploadFile> files, CancellationToken ct = default)
    {
        var form = new MultipartFormDataContent();
        foreach (var f in files)
        {
            var part = new StreamContent(f.Content);
            if (!string.IsNullOrWhiteSpace(f.ContentType))
                part.Headers.ContentType = new MediaTypeHeaderValue(f.ContentType);
            form.Add(part, "files", f.FileName);
        }
        return api.PostMultipartAsync<bool>(HttpMethod.Post, $"SalesData/{id}/files", form, ct);
    }

    /// <summary>Deletes a single attachment from a sales data record.</summary>
    public Task DeleteFileAsync(Guid id, int fileId, CancellationToken ct = default)
        => api.DeleteAsync($"SalesData/{id}/files/{fileId}", ct);
}
