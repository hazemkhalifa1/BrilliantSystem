using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BrilliantSystem.Web.Services;

/// <summary>
/// Circuit-scoped service driving the global <c>FilePreviewModal</c> so every
/// page previews files identically to Employee Details.
/// </summary>
public sealed class FilePreviewService : IAsyncDisposable
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly IJSRuntime _js;
    private readonly StatusBarState _status;
    private readonly NavigationManager _nav;

    public FilePreviewService(
        IHttpClientFactory httpFactory,
        IJSRuntime js,
        StatusBarState status,
        NavigationManager nav)
    {
        _httpFactory = httpFactory;
        _js = js;
        _status = status;
        _nav = nav;
        _nav.LocationChanged += OnLocationChanged;
    }

    public string? PreviewUrl { get; private set; }
    public string PreviewTitle { get; private set; } = string.Empty;
    public bool IsOpen => PreviewUrl is not null;

    public event Action? OnChanged;

    public async Task OpenBytesAsync(string title, byte[] bytes, string pathOrFileName, CancellationToken ct = default)
    {
        if (bytes is null || bytes.Length == 0)
        {
            _status.Show("err", "File is empty or could not be loaded.");
            return;
        }

        var contentType = ContentTypeOf(pathOrFileName);
        if (!IsPreviewable(pathOrFileName))
        {
            var fileName = ExtractFileName(pathOrFileName);
            await _js.InvokeVoidAsync("brilliant.downloadFile", ct, fileName, Convert.ToBase64String(bytes), contentType);
            return;
        }

        await RevokeCurrentAsync();
        PreviewTitle = title;
        PreviewUrl = await _js.InvokeAsync<string>("brilliant.createBlobUrl", ct, bytes, contentType);
        OnChanged?.Invoke();
    }

    public async Task OpenStoredFileAsync(string title, string? storedPathOrUrl, CancellationToken ct = default)
    {
        var resolved = ResolveUrl(storedPathOrUrl);
        if (resolved is null)
        {
            _status.Show("err", "File path is missing.");
            return;
        }

        try
        {
            using var client = _httpFactory.CreateClient();
            using var response = await client.GetAsync(resolved, ct);
            if (!response.IsSuccessStatusCode)
            {
                _status.Show("err", $"Could not load file ({(int)response.StatusCode}).");
                return;
            }

            var bytes = await response.Content.ReadAsByteArrayAsync(ct);
            var fileName = ExtractFileName(resolved);
            var displayTitle = string.IsNullOrWhiteSpace(title) ? fileName : $"{title} // {fileName}";
            await OpenBytesAsync(displayTitle, bytes, resolved, ct);
        }
        catch (Exception ex)
        {
            _status.Show("err", ex.Message);
        }
    }

    public async Task CloseAsync()
    {
        await RevokeCurrentAsync();
        PreviewTitle = string.Empty;
        OnChanged?.Invoke();
    }

    private string? ResolveUrl(string? storedPathOrUrl)
    {
        if (string.IsNullOrWhiteSpace(storedPathOrUrl)) return null;

        if (storedPathOrUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || storedPathOrUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return storedPathOrUrl;

        using var apiClient = _httpFactory.CreateClient("api-raw");
        var baseUri = apiClient.BaseAddress;
        var origin = baseUri is not null ? $"{baseUri.Scheme}://{baseUri.Authority}" : string.Empty;
        if (string.IsNullOrEmpty(origin)) return null;

        var normalized = storedPathOrUrl.Replace('\\', '/');
        const string marker = "/uploads/";
        var idx = normalized.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (idx >= 0)
        {
            var relative = normalized[(idx + marker.Length)..];
            var safe = string.Join('/', relative.Split('/', StringSplitOptions.RemoveEmptyEntries).Select(Uri.EscapeDataString));
            return $"{origin}/uploads/{safe}";
        }

        var trimmed = normalized.TrimStart('/');
        var encoded = string.Join('/', trimmed.Split('/', StringSplitOptions.RemoveEmptyEntries).Select(Uri.EscapeDataString));
        return $"{origin}/{encoded}";
    }

    public static string ExtractFileName(string? pathOrUrl)
    {
        if (string.IsNullOrWhiteSpace(pathOrUrl)) return "document";
        var normalized = pathOrUrl.Replace('\\', '/');
        var q = normalized.IndexOf('?');
        if (q >= 0) normalized = normalized[..q];
        var name = Path.GetFileName(normalized);
        try { name = Uri.UnescapeDataString(name); } catch { }
        if (name.Length > 37 && Guid.TryParse(name[..36], out _))
            name = name[37..];
        return string.IsNullOrWhiteSpace(name) ? "document" : name;
    }

    public static string ContentTypeOf(string pathOrUrl)
    {
        var clean = pathOrUrl.Replace('\\', '/');
        var q = clean.IndexOf('?');
        if (q >= 0) clean = clean[..q];
        return Path.GetExtension(clean).ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".svg" => "image/svg+xml",
            ".txt" => "text/plain",
            _ => "application/octet-stream"
        };
    }

    private static bool IsPreviewable(string pathOrUrl)
        => ContentTypeOf(pathOrUrl) != "application/octet-stream";

    private async Task RevokeCurrentAsync()
    {
        if (PreviewUrl is null) return;
        var old = PreviewUrl;
        PreviewUrl = null;
        try { await _js.InvokeVoidAsync("brilliant.revokeBlobUrl", old); } catch { }
    }

    private void OnLocationChanged(object? sender, Microsoft.AspNetCore.Components.Routing.LocationChangedEventArgs e)
    {
        if (PreviewUrl is not null)
            _ = CloseAsync();
    }

    public async ValueTask DisposeAsync()
    {
        _nav.LocationChanged -= OnLocationChanged;
        await RevokeCurrentAsync();
    }
}
