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
    public string FileOrigin => api.FileOrigin;

    public Task<RequestCountDto?> GetCountAsync(CancellationToken ct = default)
        => api.GetAsync<RequestCountDto>("Request/count", ct);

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


    public Task<PagedDto<RequestDto>?> GetAllAsync(string? search = null, int? requestType = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var qs = new PagedQuery(search, page, pageSize).ToQueryString();
        if (requestType.HasValue)
            qs += $"&requestType={requestType.Value}";
        return api.GetAsync<PagedDto<RequestDto>>($"Request?{qs}", ct);
    }

    public Task<RequestDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<RequestDto>($"Request/{id}", ct);

    public Task<LeaveRecordRequestDetailsDto?> GetLeaveRequestAsync(Guid requestId, CancellationToken ct = default)
        => api.GetAsync<LeaveRecordRequestDetailsDto>($"LeaveRequest/{requestId}", ct);

    public Task<ManufacturingOrderRequestDetailsDto?> GetManufacturingOrderRequestAsync(Guid requestId, CancellationToken ct = default)
        => api.GetAsync<ManufacturingOrderRequestDetailsDto>($"ManufacturingOrderRequest/{requestId}", ct);

    public async Task<bool> AcceptAddOrderRequestAsync(Guid requestId, IEnumerable<AddOrderItemDto> items, bool confirmPriceChanges = false, string? comment = null, CancellationToken ct = default)
    {
        var body = new
        {
            Items = items.Select(i => new { OrderItemId = i.Id, WarehouseId = i.WarehouseId, NewPrice = i.NewPrice ?? 0m }).ToList(),
            ConfirmPriceChanges = confirmPriceChanges
        };

        var qs = string.Empty;
        if (!string.IsNullOrWhiteSpace(comment)) qs = $"?comment={Uri.EscapeDataString(comment)}";

        return await api.PostAsync<object, bool>($"AddOrderRequest/{requestId}/accept{qs}", body, ct);
    }

    public async Task<bool> AcceptReleaseOrderRequestAsync(Guid requestId, IEnumerable<ReleaseOrderItemDto> items, bool confirmPriceChanges = false, string? comment = null, CancellationToken ct = default)
    {
        var body = new
        {
            Items = items.Select(i => new { OrderItemId = i.Id, NewPrice = i.Price }).ToList(),
            ConfirmPriceChanges = confirmPriceChanges
        };

        var qs = string.Empty;
        if (!string.IsNullOrWhiteSpace(comment)) qs = $"?comment={Uri.EscapeDataString(comment)}";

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

    public async Task<bool> AcceptManufacturingOrderRequestAsync(Guid requestId, string? comment = null, CancellationToken ct = default)
    {
        var url = $"ManufacturingOrderRequest/{requestId}/accept";
        if (!string.IsNullOrWhiteSpace(comment))
            url += $"?comment={Uri.EscapeDataString(comment.Trim())}";
        return await api.PostAsync<object, bool>(url, new { }, ct);
    }

    public async Task<bool> RejectManufacturingOrderRequestAsync(Guid requestId, string? comment = null, CancellationToken ct = default)
    {
        var url = $"ManufacturingOrderRequest/{requestId}/reject";
        if (!string.IsNullOrWhiteSpace(comment))
            url += $"?comment={Uri.EscapeDataString(comment.Trim())}";
        return await api.PostAsync<object, bool>(url, new { }, ct);
    }

    public async Task<bool> CancelManufacturingOrderRequestAsync(Guid manufacturingOrderId, CancellationToken ct = default)
        => await api.PostAsync<object, bool>($"ManufacturingOrderRequest/cancel/{manufacturingOrderId}", new { }, ct);

    public Task<PurchaseOrderRequestDetailsDto?> GetPurchaseOrderRequestAsync(Guid requestId, CancellationToken ct = default)
        => api.GetAsync<PurchaseOrderRequestDetailsDto>($"PurchaseOrderRequest/{requestId}", ct);

    public async Task<bool> AcceptPurchaseOrderRequestAsync(Guid requestId, string? comment = null, CancellationToken ct = default)
    {
        var url = $"PurchaseOrderRequest/{requestId}/accept";
        if (!string.IsNullOrWhiteSpace(comment))
            url += $"?comment={Uri.EscapeDataString(comment.Trim())}";
        return await api.PostAsync<object, bool>(url, new { }, ct);
    }

    public async Task<bool> RejectPurchaseOrderRequestAsync(Guid requestId, string? comment = null, CancellationToken ct = default)
    {
        var url = $"PurchaseOrderRequest/{requestId}/reject";
        if (!string.IsNullOrWhiteSpace(comment))
            url += $"?comment={Uri.EscapeDataString(comment.Trim())}";
        return await api.PostAsync<object, bool>(url, new { }, ct);
    }

    public async Task<bool> CancelPurchaseOrderRequestAsync(Guid purchaseOrderId, CancellationToken ct = default)
        => await api.PostAsync<object, bool>($"PurchaseOrderRequest/cancel/{purchaseOrderId}", new { }, ct);

}
