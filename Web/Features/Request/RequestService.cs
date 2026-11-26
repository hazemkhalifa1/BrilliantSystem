using BrilliantSystem.Web.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BrilliantSystem.Web.Services;

public class RequestCountDto
{
    public int TotalRequest { get; set; }
    public int TotalWaitingRequest { get; set; }
}

public class RequestService(ApiClient api)
{
    /// <summary>Origin (scheme://host:port) of the API, used to build absolute URLs for uploaded files.</summary>
    public string FileOrigin => api.FileOrigin;

    public Task<RequestCountDto?> GetCountAsync(CancellationToken ct = default)
        => api.GetAsync<RequestCountDto>("Request/count", ct);

    /// <summary>
    /// Uploads the supporting document (PDF / image) that documents the decision
    /// on the step currently awaiting approval. Returns the stored relative URL.
    /// Route: POST api/Request/{id}/attachment
    /// </summary>
    public async Task<string?> UploadAttachmentAsync(Guid requestId, IBrowserFile file, CancellationToken ct = default)
    {
        var buffer = new MemoryStream();
        await using (var stream = file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024, ct))
            await stream.CopyToAsync(buffer, ct);
        buffer.Position = 0;

        using var content = new MultipartFormDataContent
        {
            { new StreamContent(buffer), "file", file.Name }
        };

        return await api.PostMultipartAsync<string>(
            HttpMethod.Post, $"Request/{requestId}/attachment", content, ct,
            tag: $"reqattach:{requestId}:{file.Name}:{file.Size}");
    }

    /// <summary>Absolute URL for a stored attachment (relative path under /uploads).</summary>
    public string AttachmentUrl(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return "#";
        if (relativePath.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return relativePath;
        return FileOrigin.TrimEnd('/') + "/" + relativePath.TrimStart('/');
    }

    public Task<PagedDto<RequestDto>?> GetAllAsync(string? search = null, int? requestType = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var qs = new PagedQuery(search, page, pageSize).ToQueryString();
        if (requestType.HasValue)
            qs += $"&requestType={requestType.Value}";
        return api.GetAsync<PagedDto<RequestDto>>($"Request?{qs}", ct);
    }

    public Task<RequestDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<RequestDto>($"Request/{id}", ct);

    /// <summary>
    /// Type-specific endpoint: fetch the composite LeaveRecord + Request.
    /// Route: GET api/LeaveRequest/{requestId} -> LeaveRequestController.GetByRequestId
    /// </summary>
    public Task<LeaveRecordRequestDetailsDto?> GetLeaveRequestAsync(Guid requestId, CancellationToken ct = default)
        => api.GetAsync<LeaveRecordRequestDetailsDto>($"LeaveRequest/{requestId}", ct);

    /// <summary>
    /// Type-specific endpoint: fetch the composite ManufacturingOrder + Request.
    /// Route: GET api/ManufacturingOrderRequest/{requestId} -> ManufacturingOrderRequestController.GetByRequestId
    /// </summary>
    public Task<ManufacturingOrderRequestDetailsDto?> GetManufacturingOrderRequestAsync(Guid requestId, CancellationToken ct = default)
        => api.GetAsync<ManufacturingOrderRequestDetailsDto>($"ManufacturingOrderRequest/{requestId}", ct);

    public async Task<bool> AcceptAddOrderRequestAsync(Guid requestId, IEnumerable<BrilliantSystem.Web.Models.AddOrderItemDto> items, bool confirmPriceChanges = false, string? comment = null, CancellationToken ct = default)
    {
        var body = new
        {
            Items = items.Select(i => new { OrderItemId = i.Id, NewPrice = i.NewPrice }).ToList(),
            ConfirmPriceChanges = confirmPriceChanges
        };

        var qs = string.Empty;
        if (!string.IsNullOrWhiteSpace(comment)) qs = $"?comment={Uri.EscapeDataString(comment)}";

        // AddOrder-specific feature endpoint; it takes the workflow, price and stock
        // changes in one command instead of the generic Request/{id}/accept hop.
        return await api.PostAsync<object, bool>($"AddOrderRequest/{requestId}/accept{qs}", body, ct);
    }

    public async Task<bool> AcceptReleaseOrderRequestAsync(Guid requestId, IEnumerable<BrilliantSystem.Web.Models.ReleaseOrderItemDto> items, bool confirmPriceChanges = false, string? comment = null, CancellationToken ct = default)
    {
        var body = new
        {
            Items = items.Select(i => new { OrderItemId = i.Id, NewPrice = i.Price }).ToList(),
            ConfirmPriceChanges = confirmPriceChanges
        };

        var qs = string.Empty;
        if (!string.IsNullOrWhiteSpace(comment)) qs = $"?comment={Uri.EscapeDataString(comment)}";

        // ReleaseOrder-specific feature endpoint; it takes the workflow, price and stock
        // changes in one command instead of the generic Request/{id}/accept hop.
        return await api.PostAsync<object, bool>($"ReleaseOrder/{requestId}/accept{qs}", body, ct);
    }

    public async Task<bool> AcceptAsync(Guid id, string? comment = null, CancellationToken ct = default)
    {
        var url = $"Request/{id}/accept";
        if (!string.IsNullOrWhiteSpace(comment))
            url += $"?comment={Uri.EscapeDataString(comment.Trim())}";
        var res = await api.PostAsync<object, bool>(url, new { }, ct);
        return res;
    }

    public async Task<bool> RejectAsync(Guid id, CancellationToken ct = default)
    {
        var res = await api.PostAsync<object, bool>($"Request/{id}/reject", new { }, ct);
        return res;
    }

    /// <summary>
    /// Manufacturing-specific approval. Unlike the generic Request/{id}/accept this
    /// also flips the order to InProduction and consumes the BOM component stock.
    /// Route: POST api/ManufacturingOrderRequest/{requestId}/accept
    /// </summary>
    public async Task<bool> AcceptManufacturingOrderRequestAsync(Guid requestId, string? comment = null, CancellationToken ct = default)
    {
        var url = $"ManufacturingOrderRequest/{requestId}/accept";
        if (!string.IsNullOrWhiteSpace(comment))
            url += $"?comment={Uri.EscapeDataString(comment.Trim())}";
        return await api.PostAsync<object, bool>(url, new { }, ct);
    }

    /// <summary>
    /// Manufacturing-specific rejection; cancels the linked order as well.
    /// Route: POST api/ManufacturingOrderRequest/{requestId}/reject
    /// </summary>
    public async Task<bool> RejectManufacturingOrderRequestAsync(Guid requestId, string? comment = null, CancellationToken ct = default)
    {
        var url = $"ManufacturingOrderRequest/{requestId}/reject";
        if (!string.IsNullOrWhiteSpace(comment))
            url += $"?comment={Uri.EscapeDataString(comment.Trim())}";
        return await api.PostAsync<object, bool>(url, new { }, ct);
    }

    /// <summary>
    /// Route: POST api/ManufacturingOrderRequest/cancel/{manufacturingOrderId}
    /// </summary>
    public async Task<bool> CancelManufacturingOrderRequestAsync(Guid manufacturingOrderId, CancellationToken ct = default)
        => await api.PostAsync<object, bool>($"ManufacturingOrderRequest/cancel/{manufacturingOrderId}", new { }, ct);

    /// <summary>
    /// Type-specific endpoint: fetch the composite PurchaseOrder + Request.
    /// Route: GET api/PurchaseOrderRequest/{requestId}
    /// </summary>
    public Task<PurchaseOrderRequestDetailsDto?> GetPurchaseOrderRequestAsync(Guid requestId, CancellationToken ct = default)
        => api.GetAsync<PurchaseOrderRequestDetailsDto>($"PurchaseOrderRequest/{requestId}", ct);

    /// <summary>
    /// Purchase-order-specific approval; moves the linked order to InProgress.
    /// Route: POST api/PurchaseOrderRequest/{requestId}/accept
    /// </summary>
    public async Task<bool> AcceptPurchaseOrderRequestAsync(Guid requestId, string? comment = null, CancellationToken ct = default)
    {
        var url = $"PurchaseOrderRequest/{requestId}/accept";
        if (!string.IsNullOrWhiteSpace(comment))
            url += $"?comment={Uri.EscapeDataString(comment.Trim())}";
        return await api.PostAsync<object, bool>(url, new { }, ct);
    }

    /// <summary>
    /// Route: POST api/PurchaseOrderRequest/{requestId}/reject
    /// </summary>
    public async Task<bool> RejectPurchaseOrderRequestAsync(Guid requestId, string? comment = null, CancellationToken ct = default)
    {
        var url = $"PurchaseOrderRequest/{requestId}/reject";
        if (!string.IsNullOrWhiteSpace(comment))
            url += $"?comment={Uri.EscapeDataString(comment.Trim())}";
        return await api.PostAsync<object, bool>(url, new { }, ct);
    }

    /// <summary>
    /// Route: POST api/PurchaseOrderRequest/cancel/{purchaseOrderId}
    /// </summary>
    public async Task<bool> CancelPurchaseOrderRequestAsync(Guid purchaseOrderId, CancellationToken ct = default)
        => await api.PostAsync<object, bool>($"PurchaseOrderRequest/cancel/{purchaseOrderId}", new { }, ct);

}
