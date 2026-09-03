namespace BrilliantSystem.Web.Services;

public record PagedQuery(string? Search, int Page, int PageSize)
{
    public string ToQueryString()
    {
        var qs = new List<string>();
        if (!string.IsNullOrWhiteSpace(Search)) qs.Add($"search={Uri.EscapeDataString(Search)}");
        qs.Add($"page={Page}");
        qs.Add($"pageSize={PageSize}");
        return string.Join("&", qs);
    }
}
