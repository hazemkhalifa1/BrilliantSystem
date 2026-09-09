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

    public async Task<EmployeeHiringDocDto?> UploadAsync(Guid employeeId, Guid hiringDocId, IBrowserFile file, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent
        {
            { new StringContent(employeeId.ToString()), "employeeId" },
            { new StringContent(hiringDocId.ToString()), "hiringDocId" },
            {
                new StreamContent(file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024)),
                "file", file.Name
            }
        };
        return await api.PostMultipartAsync<EmployeeHiringDocDto>(HttpMethod.Post, "EmployeeHiringDocs", content, ct);
    }

    public async Task<EmployeeHiringDocDto?> UpdateAsync(Guid id, Guid employeeId, Guid hiringDocId, IBrowserFile file, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent
        {
            { new StringContent(id.ToString()), "id" },
            { new StringContent(employeeId.ToString()), "employeeId" },
            { new StringContent(hiringDocId.ToString()), "hiringDocId" },
            {
                new StreamContent(file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024)),
                "file", file.Name
            }
        };
        return await api.PostMultipartAsync<EmployeeHiringDocDto>(HttpMethod.Put, $"EmployeeHiringDocs/{id}", content, ct);
    }

    public Task<byte[]> GetFileAsync(Guid id, CancellationToken ct = default)
        => api.GetFileAsync($"EmployeeHiringDocs/{id}/file", ct);
}
