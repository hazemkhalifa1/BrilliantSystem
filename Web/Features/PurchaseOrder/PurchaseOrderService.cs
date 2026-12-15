using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class PurchaseOrderService(ApiClient api)
{
    public Task<PagedDto<PurchaseOrderDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<PurchaseOrderDto>>($"PurchaseOrder?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<PurchaseOrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<PurchaseOrderDto>($"PurchaseOrder/{id}", ct);

    public async Task<bool> CreateRequestAsync(CreatePurchaseOrderRequest req, Microsoft.AspNetCore.Components.Forms.IBrowserFile? file = null, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent();
        if (req.SupplierId.HasValue)
            content.Add(new StringContent(req.SupplierId.Value.ToString()), "SupplierId");
        content.Add(new StringContent(req.ArrivedDate.ToString("yyyy-MM-dd")), "ArrivedDate");
        content.Add(new StringContent(req.PurchaseOrderType.ToString()), "PurchaseOrderType");
        if (!string.IsNullOrWhiteSpace(req.Description))
            content.Add(new StringContent(req.Description), "Description");
        if (!string.IsNullOrWhiteSpace(req.Payment))
            content.Add(new StringContent(req.Payment), "Payment");

        for (var i = 0; i < req.Items.Count; i++)
        {
            var item = req.Items[i];
            content.Add(new StringContent(item.ProductId.ToString()), $"Items[{i}].ProductId");
            content.Add(new StringContent(item.Quantity.ToString(System.Globalization.CultureInfo.InvariantCulture)), $"Items[{i}].Quantity");
            content.Add(new StringContent(item.Price.ToString(System.Globalization.CultureInfo.InvariantCulture)), $"Items[{i}].Price");
        }

        if (file is not null)
        {
            var buffer = new MemoryStream();
            await using (var stream = file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024, ct))
                await stream.CopyToAsync(buffer, ct);
            buffer.Position = 0;
            content.Add(new StreamContent(buffer), "File", file.Name);
        }

        return await api.PostMultipartAsync<bool>(
            HttpMethod.Post, "PurchaseOrderRequest/create", content, ct,
            tag: $"pocreate:{req.SupplierId}:{req.PurchaseOrderType}:{req.Items.Count}:{file?.Name}:{file?.Size}") ;
    }

    public Task<bool> FinishAsync(Guid purchaseOrderId, CancellationToken ct = default)
        => api.PostAsync<FinishPurchaseOrderRequest, bool>("PurchaseOrder/finish", new FinishPurchaseOrderRequest { PurchaseOrderId = purchaseOrderId }, ct);

    public Task<bool> CancelAsync(Guid purchaseOrderId, CancellationToken ct = default)
        => api.PostAsync<object, bool>($"PurchaseOrderRequest/cancel/{purchaseOrderId}", new { }, ct);
}