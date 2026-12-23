using System.Net.Http.Headers;
using BrilliantSystem.Web.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BrilliantSystem.Web.Services;

public class BOQRequestService(ApiClient api)
{
    private const long MaxFileSize = 25 * 1024 * 1024;

    /// <summary>
    /// Submits a BOQ request for an existing sales-data record by calling the
    /// backend CreateBOQRequest feature. The employee is resolved server-side.
    /// </summary>
    public Task<bool?> CreateAsync(Guid salesDataId, string? description = null, CancellationToken ct = default)
        => api.PostAsync<object, bool?>(
            "BOQRequest/create",
            new { SalesDataId = salesDataId, Description = description },
            ct);

    /// <summary>
    /// Loads the composite BOQ request (workflow request + sales data) through
    /// the existing GetRequestById query.
    /// Route: GET api/BOQRequest/{requestId}
    /// </summary>
    public Task<BOQRequestDetailsDto?> GetByIdAsync(Guid requestId, CancellationToken ct = default)
        => api.GetAsync<BOQRequestDetailsDto>($"BOQRequest/{requestId}", ct);

    /// <summary>
    /// Accepts a BOQ request with an optional comment, customer name, and optional project files.
    /// Route: POST api/BOQRequest/{requestId}/accept
    /// </summary>
    public async Task<bool> AcceptAsync(
        Guid requestId,
        string? comment = null,
        string? customerName = null,
        IReadOnlyList<IBrowserFile>? files = null,
        CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent();
        if (!string.IsNullOrWhiteSpace(comment))
            content.Add(new StringContent(comment.Trim()), "comment");
        if (!string.IsNullOrWhiteSpace(customerName))
            content.Add(new StringContent(customerName.Trim()), "customerName");

        var buffers = new List<MemoryStream>();
        try
        {
            if (files is { Count: > 0 })
            {
                foreach (var file in files)
                {
                    var buffer = new MemoryStream();
                    buffers.Add(buffer);
                    await using (var stream = file.OpenReadStream(maxAllowedSize: MaxFileSize, ct))
                        await stream.CopyToAsync(buffer, ct);

                    buffer.Position = 0;
                    var part = new StreamContent(buffer);
                    if (!string.IsNullOrWhiteSpace(file.ContentType))
                        part.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                    content.Add(part, "files", file.Name);
                }
            }

            return await api.PostMultipartAsync<bool>(
                HttpMethod.Post,
                $"BOQRequest/{requestId}/accept",
                content,
                ct,
                tag: $"boq-accept:{requestId}");
        }
        finally
        {
            foreach (var b in buffers)
                await b.DisposeAsync();
        }
    }
}
