using BrilliantSystem.Web.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BrilliantSystem.Web.Services;

public class CustomerService(ApiClient api)
{
    private const long MaxUploadSize = 50 * 1024 * 1024;

    /// <summary>Origin (scheme://host:port) of the API, used to build absolute URLs for uploaded files.</summary>
    public string FileOrigin => api.FileOrigin;

    public Task<List<CustomerDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
        => api.GetAsync<List<CustomerDto>>($"Customers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<PagedDto<CustomerDto>?> GetPagedAsync(string? search = null, int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<CustomerDto>>($"Customers?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

    public Task<CustomerDetailsDto?> GetDetailsAsync(Guid id, CancellationToken ct = default)
        => api.GetAsync<CustomerDetailsDto>($"Customers/{id}", ct);

    /// <summary>
    /// Lightweight Id + Name list (GET api/Customers/names) for dropdowns.
    /// Route: GET api/Customers/names -> CustomersController.GetNames
    /// </summary>
    public Task<List<CustomerNameDto>?> GetNamesAsync(CancellationToken ct = default)
        => api.GetAsync<List<CustomerNameDto>>("Customers/names", ct);

    public async Task<bool> CreateAsync(CustomerSaveRequest req, CancellationToken ct = default)
    {
        using var content = BuildContent(req);
        return await api.PostMultipartAsync<bool>(
            HttpMethod.Post, "Customers", content, ct,
            tag: $"customer-create:{req.Name}:{req.Address}:{req.TaxCardDocument?.Name}:{req.CommercialRegisterDocument?.Name}:{req.VatCertificateDocument?.Name}:{req.ManufacturingCertificateDocument?.Name}");
    }

    public async Task<bool> UpdateAsync(Guid id, CustomerSaveRequest req, CancellationToken ct = default)
    {
        using var content = BuildContent(req);
        return await api.PostMultipartAsync<bool>(
            HttpMethod.Put, $"Customers/{id}", content, ct,
            tag: $"customer-update:{id}:{req.TaxCardDocument?.Name}:{req.CommercialRegisterDocument?.Name}:{req.VatCertificateDocument?.Name}:{req.ManufacturingCertificateDocument?.Name}");
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => api.DeleteAsync($"Customers/{id}", ct);

    /// <summary>Absolute URL for a document stored under the API's /uploads folder.</summary>
    public string DocumentUrl(string? storedPath)
    {
        if (string.IsNullOrWhiteSpace(storedPath)) return "#";

        var normalized = storedPath.Replace('\\', '/');
        var marker = "/uploads/";
        var index = normalized.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        var relative = index >= 0 ? normalized[(index + marker.Length)..] : normalized.TrimStart('/');

        var safe = string.Join('/', relative.Split('/', StringSplitOptions.RemoveEmptyEntries)
            .Select(Uri.EscapeDataString));

        return $"{FileOrigin.TrimEnd('/')}/uploads/{safe}";
    }

    /// <summary>File name shown in links, taken from the stored full path.</summary>
    public static string DocumentName(string? storedPath)
        => string.IsNullOrWhiteSpace(storedPath)
            ? string.Empty
            : Path.GetFileName(storedPath.Replace('\\', '/'));

    private static MultipartFormDataContent BuildContent(CustomerSaveRequest req)
    {
        var content = new MultipartFormDataContent
        {
            { new StringContent(req.Name ?? string.Empty), "Name" },
            { new StringContent(req.Address ?? string.Empty), "Address" }
        };

        for (var i = 0; i < req.ContactPeople.Count; i++)
        {
            var p = req.ContactPeople[i];
            content.Add(new StringContent(p.Name ?? string.Empty), $"ContactPeople[{i}].Name");
            content.Add(new StringContent(p.Title ?? string.Empty), $"ContactPeople[{i}].Title");
            content.Add(new StringContent(p.PhoneNumber ?? string.Empty), $"ContactPeople[{i}].PhoneNumber");
            content.Add(new StringContent(p.Email ?? string.Empty), $"ContactPeople[{i}].Email");
        }

        AddFile(content, "TaxCardDocument", req.TaxCardDocument);
        AddFile(content, "CommercialRegisterDocument", req.CommercialRegisterDocument);
        AddFile(content, "VatCertificateDocument", req.VatCertificateDocument);
        AddFile(content, "ManufacturingCertificateDocument", req.ManufacturingCertificateDocument);

        return content;
    }

    private static void AddFile(MultipartFormDataContent content, string field, IBrowserFile? file)
    {
        if (file is null) return;
        var stream = file.OpenReadStream(MaxUploadSize);
        content.Add(new StreamContent(stream), field, file.Name);
    }
}
