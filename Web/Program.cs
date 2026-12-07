using BrilliantSystem.Web.Components;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Localization;
using Serilog;
using Serilog.Events;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading;

var culture = new CultureInfo("en-US");
culture.DateTimeFormat.ShortDatePattern = "dd-MM-yyyy";
culture.DateTimeFormat.DateSeparator = "-";

CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;
Thread.CurrentThread.CurrentCulture = culture;
Thread.CurrentThread.CurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
               .WriteTo.Console()
               .WriteTo.File("logs/app-.log",
                   rollingInterval: RollingInterval.Day,
                   retainedFileCountLimit: 30,
                   outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level}] {Message}{NewLine}{Exception}")
               .MinimumLevel.Information()
               .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Error)
               .MinimumLevel.Override("System", LogEventLevel.Warning)
               .CreateLogger();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(o =>
    {
        o.DetailedErrors = builder.Environment.IsDevelopment();
        // Files are streamed to the server over the Blazor circuit. The framework
        // aborts the stream ("Did not receive any data in the allotted time") if a
        // file chunk doesn't arrive within JSInteropDefaultCallTimeout (1 min by
        // default). Give slow / large uploads a realistic window.
        o.JSInteropDefaultCallTimeout = TimeSpan.FromMinutes(10);
    });

// ---- Session / Auth ----
builder.Services.AddScoped<SessionState>();
builder.Services.AddScoped<StatusBarState>();
builder.Services.AddScoped<EmployeesListState>();
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<CustomAuthStateProvider>());
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.Cookie.Name = "brilliant.gateway";
        o.Cookie.HttpOnly = true;
        o.ExpireTimeSpan = TimeSpan.FromDays(7);
        o.LoginPath = "/login";
        o.AccessDeniedPath = "/login";
    });
builder.Services.AddSerilog();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

// ---- HTTP ----
var apiBaseUrl = builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5027/api/";

// Public website (hiring management). The system token is read from config or
// the SYSTEM_API_TOKEN env var; it stays server-side and is never sent down.
var hiringBaseUrl = builder.Configuration["Hiring:BaseUrl"] ?? "https://www.brilliant-eng.com/";
if (!hiringBaseUrl.EndsWith('/')) hiringBaseUrl += '/';

builder.Services.AddHttpClient("hiring", c => c.BaseAddress = new Uri(hiringBaseUrl));

builder.Services.AddScoped<AuthApiService>();

builder.Services.AddHttpClient("api-raw", c => c.BaseAddress = new Uri(apiBaseUrl));

builder.Services.AddHttpClient("api", c => c.BaseAddress = new Uri(apiBaseUrl));

// One guard per circuit: every ApiClient in the circuit shares it so duplicate
// (double/triple click) requests are collapsed system-wide.
builder.Services.AddScoped<RequestGuard>();

// ApiClient + all module services share the authorized client.
builder.Services.AddTransient(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new ApiClient(
        factory.CreateClient("api"),
        sp.GetRequiredService<SessionState>(),
        sp.GetRequiredService<AuthApiService>(),
        sp.GetRequiredService<CustomAuthStateProvider>(),
        sp.GetRequiredService<RequestGuard>(),
        sp.GetRequiredService<ILogger<ApiClient>>());
});
builder.Services.AddTransient<AuthApiService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new AuthApiService(factory.CreateClient("api-raw"));
});

// ---- Module services ----
builder.Services.AddScoped<BrandService>();
builder.Services.AddScoped<SectorService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<ProductCategoryService>();
builder.Services.AddScoped<WarehouseService>();
builder.Services.AddScoped<StockService>();
builder.Services.AddScoped<AddOrderService>();
    builder.Services.AddScoped<ReleaseOrderService>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<HiringDocTypeService>();
builder.Services.AddScoped<HiringDocService>();
builder.Services.AddScoped<EmployeeDocService>();
builder.Services.AddScoped<ContractRenewService>();
builder.Services.AddScoped<LeaveService>();
builder.Services.AddScoped<ExitPermitService>();
builder.Services.AddScoped<SalesDataService>();
builder.Services.AddScoped<BOQRequestService>();
builder.Services.AddScoped<ShiftService>();
builder.Services.AddScoped<BomService>();
        builder.Services.AddScoped<ManufacturingOrderService>();
builder.Services.AddScoped<PurchaseOrderService>();
builder.Services.AddScoped<AttendanceService>();

// ---- Finance services ----
builder.Services.AddScoped<BankService>();
builder.Services.AddScoped<BankAccountService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<SheetOfferService>();
builder.Services.AddScoped<SupplierService>();
builder.Services.AddScoped<AccountsService>();
builder.Services.AddScoped<NotificationService>();
    builder.Services.AddScoped<CashService>();
    // builder.Services.AddScoped<AdvanceService>(); // تم تعطيل // العهد مؤقتاً
    builder.Services.AddScoped<JournalEntryService>();

// ---- Employee Portal ----
builder.Services.AddScoped<PortalService>();

// ---- Localization ----
builder.Services.AddScoped<LocalizationService>();

// ---- Administration services ----
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<WorkflowService>();
builder.Services.AddScoped<RequestService>();
builder.Services.AddScoped<WebsiteHiringService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseStatusCodePagesWithReExecute("/Error");
    app.UseHsts();
}

app.UseAntiforgery();

app.UseStaticFiles();

app.MapPost("/auth/exchange", async (HttpContext ctx, ExchangeDto dto) =>
{
    if (string.IsNullOrWhiteSpace(dto.AccessToken))
        return Results.BadRequest();
    try
    {
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(dto.AccessToken);
        var claims = jwt.Claims.Select(c => new Claim(c.Type, c.Value)).ToList();
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await ctx.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true });
        return Results.Ok();
    }
    catch
    {
        return Results.Unauthorized();
    }
});

app.MapPost("/auth/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Ok();
});

var supportedCultures = new[] { culture };
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};
app.UseRequestLocalization(localizationOptions);

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public sealed record ExchangeDto(string AccessToken);
