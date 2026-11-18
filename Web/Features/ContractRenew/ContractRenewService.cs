using BrilliantSystem.Web.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BrilliantSystem.Web.Services;

/// <summary>
/// Employee contract renewals: yearly renewal rows plus the signed contract
/// file. Sent as multipart because the renewal date and the optional file
/// travel together.
/// </summary>
public class ContractRenewService(ApiClient api)
{
    private const long MaxFileSize = 20 * 1024 * 1024;

    public Task<PagedDto<ContractRenewDto>?> GetByEmployeeAsync(Guid employeeId, int page = 1, int pageSize = 200, CancellationToken ct = default)
        => api.GetAsync<PagedDto<ContractRenewDto>>(
            $"EmployeeContractRenew?employeeId={employeeId}&page={page}&pageSize={pageSize}", ct);

    public async Task<bool?> CreateAsync(Guid employeeId, DateOnly renewDate, IBrowserFile? file, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent
        {
            { new StringContent(employeeId.ToString()), "employeeId" },
            { new StringContent(renewDate.ToString("yyyy-MM-dd")), "renewDate" }
        };

        var buffer = await AddFileAsync(content, file, ct);

        try
        {
            return await api.PostMultipartAsync<bool>(HttpMethod.Post, "EmployeeContractRenew", content, ct,
                tag: $"renew-create:{employeeId}:{renewDate:yyyy-MM-dd}");
        }
        finally { buffer?.Dispose(); }
    }

    public async Task<bool?> UpdateAsync(Guid id, Guid employeeId, DateOnly renewDate, IBrowserFile? file, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent
        {
            { new StringContent(id.ToString()), "id" },
            { new StringContent(employeeId.ToString()), "employeeId" },
            { new StringContent(renewDate.ToString("yyyy-MM-dd")), "renewDate" }
        };

        var buffer = await AddFileAsync(content, file, ct);

        try
        {
            return await api.PostMultipartAsync<bool>(HttpMethod.Put, $"EmployeeContractRenew/{id}", content, ct,
                tag: $"renew-update:{id}:{renewDate:yyyy-MM-dd}");
        }
        finally { buffer?.Dispose(); }
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"EmployeeContractRenew/{id}", ct);

    public Task<byte[]> GetFileAsync(Guid id, CancellationToken ct = default)
        => api.GetFileAsync($"EmployeeContractRenew/{id}/file", ct);

    /// <summary>
    /// Buffers the browser file before sending: streaming it straight into the
    /// outbound request leaves gaps that make the Blazor circuit abort the
    /// upload ("Did not receive any data...").
    /// </summary>
    private static async Task<MemoryStream?> AddFileAsync(MultipartFormDataContent content, IBrowserFile? file, CancellationToken ct)
    {
        if (file is null) return null;

        var buffer = new MemoryStream();
        await using (var stream = file.OpenReadStream(maxAllowedSize: MaxFileSize, ct))
            await stream.CopyToAsync(buffer, ct);

        buffer.Position = 0;
        content.Add(new StreamContent(buffer), "renewContractFile", file.Name);
        return buffer;
    }
}
