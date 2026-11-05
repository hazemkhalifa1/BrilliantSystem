using BrilliantSystem.Web.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BrilliantSystem.Web.Services;

public class EmployeeDocService(ApiClient api)
{
    public Task<PagedDto<EmployeeHiringDocDto>?> GetAllAsync(Guid? employeeId = null, string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (employeeId.HasValue) qs.Add($"employeeId={employeeId.Value}");
        qs.Add($"search={Uri.EscapeDataString(search ?? string.Empty)}");
        qs.Add($"page={page}");
        qs.Add($"pageSize={pageSize}");
        return api.GetAsync<PagedDto<EmployeeHiringDocDto>>($"EmployeeHiringDocs?{string.Join("&", qs)}", ct);
    }

    public async Task<EmployeeHiringDocDto?> UploadAsync(Guid employeeId, Guid hiringDocId, IBrowserFile file, string? notes = null, CancellationToken ct = default)
    {
        var buffer = await ReadFullyAsync(file, 10 * 1024 * 1024, ct);
        using var content = new MultipartFormDataContent
        {
            { new StringContent(employeeId.ToString()), "employeeId" },
            { new StringContent(hiringDocId.ToString()), "hiringDocId" },
            { new StringContent("false"), "noNeed" },
            { new StringContent(notes ?? string.Empty), "notes" },
            { new StreamContent(buffer), "file", file.Name }
        };
        return await api.PostMultipartAsync<EmployeeHiringDocDto>(HttpMethod.Post, "EmployeeHiringDocs", content, ct, tag: $"upload:{employeeId}:{hiringDocId}");
    }

    /// <summary>
    /// Marks a required doc as "not needed" for this employee — a doc record
    /// without any stored file.
    /// </summary>
    public Task<EmployeeHiringDocDto?> MarkNoNeedAsync(Guid employeeId, Guid hiringDocId, string? notes = null, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent
        {
            { new StringContent(employeeId.ToString()), "employeeId" },
            { new StringContent(hiringDocId.ToString()), "hiringDocId" },
            { new StringContent("true"), "noNeed" },
            { new StringContent(notes ?? string.Empty), "notes" }
        };
        return api.PostMultipartAsync<EmployeeHiringDocDto>(HttpMethod.Post, "EmployeeHiringDocs", content, ct, tag: $"noneed:{employeeId}:{hiringDocId}");
    }

    /// <summary>
    /// Reverts a "no need" placeholder so the document is required again.
    /// </summary>
    public Task<object?> MarkRequiredAsync(Guid id, CancellationToken ct = default)
        => api.PutAsync<object, object>($"EmployeeHiringDocs/{id}/require", null!, ct);

    /// <summary>
    /// Saves the notes of an existing doc record (an uploaded file or a
    /// "no need" placeholder) without touching its file.
    /// </summary>
    public Task<EmployeeHiringDocDto?> UpdateNotesAsync(Guid id, string? notes, CancellationToken ct = default)
        => api.PutAsync<object?, EmployeeHiringDocDto>($"EmployeeHiringDocs/{id}/notes", new { notes = notes ?? string.Empty }, ct);

    public async Task<EmployeeHiringDocDto?> UpdateAsync(Guid id, Guid employeeId, Guid hiringDocId, IBrowserFile file, string? notes = null, CancellationToken ct = default)
    {
        var buffer = await ReadFullyAsync(file, 10 * 1024 * 1024, ct);
        using var content = new MultipartFormDataContent
        {
            { new StringContent(id.ToString()), "id" },
            { new StringContent(employeeId.ToString()), "employeeId" },
            { new StringContent(hiringDocId.ToString()), "hiringDocId" },
            { new StringContent("false"), "noNeed" },
            { new StringContent(notes ?? string.Empty), "notes" },
            { new StreamContent(buffer), "file", file.Name }
        };
        return await api.PostMultipartAsync<EmployeeHiringDocDto>(HttpMethod.Put, $"EmployeeHiringDocs/{id}", content, ct, tag: $"update:{id}");
    }

    /// <summary>
    /// Reads a browser file fully into memory before it is sent. Streaming it
    /// directly into the outbound request leaves gaps between chunks that make
    /// the Blazor circuit abort the file stream ("Did not receive any data...").
    /// </summary>
    private static async Task<MemoryStream> ReadFullyAsync(IBrowserFile file, long maxSize, CancellationToken ct)
    {
        var buffer = new MemoryStream();
        await using (var stream = file.OpenReadStream(maxAllowedSize: maxSize))
            await stream.CopyToAsync(buffer, ct);
        buffer.Position = 0;
        return buffer;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"EmployeeHiringDocs/{id}", ct);

    public Task<byte[]> GetFileAsync(Guid id, CancellationToken ct = default)
        => api.GetFileAsync($"EmployeeHiringDocs/{id}/file", ct);
}
