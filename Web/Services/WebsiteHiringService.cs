using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Forms;

namespace BrilliantSystem.Web.Services;

// --------------------------------------------------------------------- //
//  Hiring management for the public website (brilliant-eng.com).        //
//  Talks to the site's own /api/hiring/* endpoints using the system     //
//  token; the token lives server-side only (never sent to the browser). //
// --------------------------------------------------------------------- //
public sealed class WebsiteHiringService
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly string? _token;
    private readonly string _origin;

    public WebsiteHiringService(IHttpClientFactory factory, IConfiguration config)
    {
        _http = factory.CreateClient("hiring");
        var baseUri = _http.BaseAddress ?? new Uri("https://www.brilliant-eng.com/");
        _origin = $"{baseUri.Scheme}://{baseUri.Authority}";
        // appsettings wins, then the documented env var
        _token = config["Hiring:SystemApiToken"] ?? Environment.GetEnvironmentVariable("SYSTEM_API_TOKEN");
    }

    /// <summary>Absolute URL for a site-relative path such as /uploads/cvs/x.pdf.</summary>
    public string AbsoluteUrl(string? path)
        => string.IsNullOrWhiteSpace(path) ? string.Empty
            : path.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? path
            : $"{_origin}{(path.StartsWith("/") ? "" : "/")}{path}";

    // ------------------------------------------------------------------ //
    //  Job postings                                                       //
    // ------------------------------------------------------------------ //

    /// <summary>Paged job postings. onlyActive=false returns every posting (management view).</summary>
    public async Task<HiringPage<HiringJob>> GetJobsAsync(bool onlyActive = false, int pageIndex = 1, int pageSize = 50)
    {
        var url = $"api/hiring/jobs?onlyActive={(onlyActive ? 1 : 0)}&pageIndex={pageIndex}&pageSize={pageSize}";
        var env = await SendAsync(HttpMethod.Get, url);
        return HiringPage<HiringJob>.From(env.Data, e => HiringJob.FromJson(e));
    }

    public async Task<HiringJob?> GetJobAsync(int id)
    {
        var env = await SendAsync(HttpMethod.Get, $"api/hiring/jobs/{id}");
        return env.Data.ValueKind is JsonValueKind.Object
            ? HiringJob.FromJson(env.Data)
            : null;
    }

    public Task<bool> CreateJobAsync(HiringJobInput input)
        => SendMutatingAsync(HttpMethod.Post, "api/hiring/jobs", input.ToBody());

    public Task<bool> UpdateJobAsync(int id, HiringJobInput input)
        => SendMutatingAsync(HttpMethod.Put, $"api/hiring/jobs/{id}", input.ToBody());

    public Task<bool> DeleteJobAsync(int id)
        => SendMutatingAsync(HttpMethod.Delete, $"api/hiring/jobs/{id}");

    // ------------------------------------------------------------------ //
    //  Applications                                                       //
    // ------------------------------------------------------------------ //

    public async Task<HiringPage<HiringApplication>> GetApplicationsAsync(
        int? jobId = null, int pageIndex = 1, int pageSize = 20)
    {
        var url = $"api/hiring/applications?pageIndex={pageIndex}&pageSize={pageSize}";
        if (jobId.HasValue) url += $"&jobId={jobId.Value}";
        var env = await SendAsync(HttpMethod.Get, url);
        return HiringPage<HiringApplication>.From(env.Data, e => HiringApplication.FromJson(e));
    }

    public async Task<HiringApplication?> GetApplicationAsync(int id)
    {
        var env = await SendAsync(HttpMethod.Get, $"api/hiring/applications/{id}");
        return env.Data.ValueKind is JsonValueKind.Object
            ? HiringApplication.FromJson(env.Data)
            : null;
    }

    public Task<bool> DeleteApplicationAsync(int id)
        => SendMutatingAsync(HttpMethod.Delete, $"api/hiring/applications/{id}");

    public async Task<HiringApplication?> UpdateApplicationNoteAsync(int id, string? note)
    {
        if (string.IsNullOrWhiteSpace(_token))
            throw new ApiException("SYSTEM_API_TOKEN is not configured (Hiring:SystemApiToken).", 401);
        var env = await SendAsync(HttpMethod.Post, "api/hiring/applications/note", new { id, note = note ?? string.Empty });
        return env.Data.ValueKind is JsonValueKind.Object
            ? HiringApplication.FromJson(env.Data)
            : null;
    }

    public async Task<HiringEnvelope> CreateApplicationAsync(HiringApplicationInput input, IBrowserFile cvFile)
    {
        const long maxCvBytes = 10L * 1024 * 1024;
        if (cvFile.Size > maxCvBytes)
            throw new ApiException("CV file size must not exceed 10 MB.", 400);

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(input.Name.Trim()), "name");
        form.Add(new StringContent(input.Phone.Trim()), "phone");
        form.Add(new StringContent(input.Email.Trim()), "email");
        form.Add(new StringContent(input.Address.Trim()), "address");
        form.Add(new StringContent(input.Education.Trim()), "education");
        form.Add(new StringContent(input.Experience.Trim()), "experience");
        form.Add(new StringContent(input.ExpectedSalary.Trim()), "expectedSalary");
        form.Add(new StringContent(input.WhenCanYouJoin.Trim()), "whenCanYouJoin");
        form.Add(new StringContent(input.WillingOctober ? "1" : "0"), "willingOctober");
        if (input.JobPostingId.HasValue && input.JobPostingId.Value > 0)
            form.Add(new StringContent(input.JobPostingId.Value.ToString()), "jobPostingId");

        await using var stream = cvFile.OpenReadStream(maxCvBytes);
        using var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        form.Add(fileContent, "cv", cvFile.Name);

        using var req = new HttpRequestMessage(HttpMethod.Post, "api/hiring/applications") { Content = form };
        return await SendRequestAsync(req);
    }

    // ------------------------------------------------------------------ //
    //  Transport                                                          //
    // ------------------------------------------------------------------ //

    private async Task<HiringEnvelope> SendAsync(HttpMethod method, string url, object? body = null)
    {
        using var req = new HttpRequestMessage(method, url);
        if (!string.IsNullOrWhiteSpace(_token))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        if (body is not null)
            req.Content = new StringContent(JsonSerializer.Serialize(body, JsonOpts), Encoding.UTF8, "application/json");

        return await SendRequestAsync(req);
    }

    private async Task<HiringEnvelope> SendRequestAsync(HttpRequestMessage req)
    {
        using var res = await _http.SendAsync(req);
        var raw = await res.Content.ReadAsStringAsync();

        JsonElement root;
        try
        {
            root = JsonDocument.Parse(string.IsNullOrWhiteSpace(raw) ? "{}" : raw).RootElement.Clone();
        }
        catch
        {
            using var fallback = JsonDocument.Parse("{}");
            root = fallback.RootElement.Clone();
        }

        // The site answers { success, message, statusCode, data } — stay tolerant
        // if a payload ever comes back as the data itself.
        var ok = true;
        string? message = null;
        var data = root;

        if (root.ValueKind == JsonValueKind.Object)
        {
            if (root.TryGetProperty("success", out var s) && s.ValueKind is JsonValueKind.True or JsonValueKind.False)
                ok = s.GetBoolean();
            if (root.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                message = m.GetString();
            if (root.TryGetProperty("data", out var d))
                data = d.Clone();
        }

        if (!res.IsSuccessStatusCode || !ok)
            throw new ApiException(
                string.IsNullOrWhiteSpace(message) ? $"Hiring API returned {(int)res.StatusCode}." : message!,
                (int)res.StatusCode);

        return new HiringEnvelope(ok, message, (int)res.StatusCode, data);
    }

    private async Task<bool> SendMutatingAsync(HttpMethod method, string url, object? body = null)
    {
        // mutations need the system token — fail with a clear hint instead of a
        // cryptic 401 from the website
        if (string.IsNullOrWhiteSpace(_token))
            throw new ApiException("SYSTEM_API_TOKEN is not configured (Hiring:SystemApiToken).", 401);
        await SendAsync(method, url, body);
        return true;
    }
}

// --------------------------------------------------------------------- //
//  Payload records                                                      //
// --------------------------------------------------------------------- //

public sealed record HiringEnvelope(bool Success, string? Message, int StatusCode, JsonElement Data);

public sealed class HiringPage<T>
{
    public List<T> Items { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageIndex { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;

    public static HiringPage<T> From(JsonElement data, Func<JsonElement, T> map)
    {
        var page = new HiringPage<T>();
        if (data.ValueKind == JsonValueKind.Array)
        {
            // a bare array means no paging envelope — treat it as one page
            page = new HiringPage<T> { Items = data.EnumerateArray().Select(map).ToList(), TotalCount = data.GetArrayLength() };
            return page;
        }
        if (data.ValueKind != JsonValueKind.Object) return page;

        var itemsEl = default(JsonElement?);
        if (data.TryGetProperty("items", out var items) && items.ValueKind == JsonValueKind.Array) itemsEl = items;
        else if (data.TryGetProperty("data", out var inner) && inner.ValueKind == JsonValueKind.Array) itemsEl = inner;

        if (itemsEl.HasValue)
            page = new HiringPage<T>
            {
                Items = itemsEl.Value.EnumerateArray().Select(map).ToList(),
                TotalCount = Num(data, "totalCount", "total", "total_count"),
                PageIndex = Num(data, "pageIndex", "page", "page_index", 1),
                PageSize = Num(data, "pageSize", "per_page", "page_size", 20)
            };
        return page;
    }

    private static int Num(JsonElement e, params object[] namesAndDefault)
    {
        var names = namesAndDefault.Where(n => n is string).Cast<string>().ToArray();
        var fallback = namesAndDefault.FirstOrDefault(n => n is int) is int d ? d : 0;
        foreach (var n in names)
            if (e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var i))
                return i;
        return fallback;
    }
}

public sealed class HiringJob
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string TitleAr { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string DescriptionAr { get; init; } = string.Empty;
    public string Experience { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public int SortOrder { get; init; }

    public string DisplayTitle(bool arabic)
        => arabic && !string.IsNullOrWhiteSpace(TitleAr) ? TitleAr
            : !string.IsNullOrWhiteSpace(Title) ? Title
            : TitleAr;

    public static HiringJob FromJson(JsonElement e)
    {
        var title = Str(e, "title");
        var titleAr = Str(e, "titleAr", "title_ar");
        return new HiringJob
        {
            Id = Num(e, "id"),
            Title = title ?? string.Empty,
            TitleAr = titleAr ?? string.Empty,
            Description = Str(e, "description") ?? string.Empty,
            DescriptionAr = Str(e, "descriptionAr", "description_ar") ?? string.Empty,
            Experience = Str(e, "experience") ?? string.Empty,
            IsActive = e.TryGetProperty("isActive", out var ia) ? ia.GetBoolean()
                : e.TryGetProperty("is_active", out var ia2) ? ia2.GetBoolean() : true,
            SortOrder = Num(e, "sortOrder", "sort_order", "order"),
        };
    }

    private static string? Str(JsonElement e, params string[] names)
    {
        foreach (var n in names)
            if (e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String)
                return v.GetString();
        return null;
    }

    private static int Num(JsonElement e, params string[] names)
    {
        foreach (var n in names)
            if (e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var i))
                return i;
        return 0;
    }
}

public sealed class HiringJobInput
{
    public int? Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleAr { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionAr { get; set; } = string.Empty;
    public string Experience { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    /// <summary>Body exactly as the site expects: title / titleAr / description / descriptionAr / experience / isActive / order.</summary>
    public Dictionary<string, object> ToBody()
    {
        var body = new Dictionary<string, object>
        {
            ["title"] = Title,
            ["titleAr"] = TitleAr,
            ["description"] = Description,
            ["descriptionAr"] = DescriptionAr,
            ["experience"] = Experience,
            ["isActive"] = IsActive,
            ["order"] = SortOrder
        };
        return body;
    }
}

public sealed class HiringApplication
{
    public int Id { get; init; }
    public int? JobPostingId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public bool WillingOctober { get; init; }
    public string Education { get; init; } = string.Empty;
    public string Experience { get; init; } = string.Empty;
    public string ExpectedSalary { get; init; } = string.Empty;
    public string AvailableFrom { get; init; } = string.Empty;
    public string CvPath { get; init; } = string.Empty;
    public bool IsRead { get; init; }
    public string CreatedAt { get; init; } = string.Empty;
    public string Note { get; init; } = string.Empty;

    public static HiringApplication FromJson(JsonElement e)
    {
        int? jobPostingId = null;
        if (e.TryGetProperty("jobPostingId", out var j) &&
            j.ValueKind == JsonValueKind.Number && j.TryGetInt32(out var ji))
            jobPostingId = ji;

        return new HiringApplication
        {
            Id = Num(e, "id"),
            JobPostingId = jobPostingId,
            Name = Str(e, "name") ?? string.Empty,
            Phone = Str(e, "phone") ?? string.Empty,
            Email = Str(e, "email") ?? string.Empty,
            Address = Str(e, "address") ?? string.Empty,
            WillingOctober = e.TryGetProperty("willingOctober", out var w) && (w.ValueKind == JsonValueKind.True
                || (w.ValueKind == JsonValueKind.String && w.GetString() is "yes" or "1" or "true")),
            Education = Str(e, "education") ?? string.Empty,
            Experience = Str(e, "experience") ?? string.Empty,
            ExpectedSalary = Str(e, "expectedSalary", "expected_salary") ?? string.Empty,
            AvailableFrom = Str(e, "availableFrom", "available_from", "whenCanYouJoin", "when_can_you_join") ?? string.Empty,
            CvPath = Str(e, "cvPath", "cv_path", "cv") ?? string.Empty,
            IsRead = e.TryGetProperty("isRead", out var r) && (r.ValueKind == JsonValueKind.True
                || (r.ValueKind == JsonValueKind.String && r.GetString() is "yes" or "1" or "true")),
            CreatedAt = Str(e, "createdAt", "created_at") ?? string.Empty,
            Note = Str(e, "note") ?? string.Empty,
        };
    }

    private static string? Str(JsonElement e, params string[] names)
    {
        foreach (var n in names)
            if (e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String)
                return v.GetString();
        return null;
    }

    private static int Num(JsonElement e, params string[] names)
    {
        foreach (var n in names)
            if (e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var i))
                return i;
        return 0;
    }
}

public sealed class HiringApplicationInput
{
    public int? JobPostingId { get; set; }
    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = string.Empty;
    [Required(ErrorMessage = "Phone is required.")]
    public string Phone { get; set; } = string.Empty;
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Address is required.")]
    public string Address { get; set; } = string.Empty;
    [Required(ErrorMessage = "Education is required.")]
    public string Education { get; set; } = string.Empty;
    [Required(ErrorMessage = "Experience is required.")]
    public string Experience { get; set; } = string.Empty;
    [Required(ErrorMessage = "Expected salary is required.")]
    public string ExpectedSalary { get; set; } = string.Empty;
    [Required(ErrorMessage = "Availability is required.")]
    public string WhenCanYouJoin { get; set; } = string.Empty;
    public bool WillingOctober { get; set; }
}
