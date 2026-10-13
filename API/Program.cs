using BrilliantSystem.Api.Extensions;
using BrilliantSystem.Application.Extensions;
using BrilliantSystem.Infrastructure.Extensions;
using BrilliantSystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;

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

// ---------------------------------------------------------------------------
// 1. Controllers + Swagger
// ---------------------------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddSerilog();

// Allow uploads up to 50 MB (project attachments are persisted under
// <content-root>/uploads and served as static files below).
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = 52_428_800);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 52_428_800);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(@"D:\Publish\BrilliantSystemAPI\DataProtection-Keys"));
// Validation is handled by the async ValidationBehavior registered in
// AddApplication(); the legacy synchronous RequestPipline duplicate was removed.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Brilliant System API", Version = "v1" });

    // Qualify duplicate class names (e.g. two HiringDocDto classes) with their
    // feature namespace so schemaIds stay unique in swagger.json.
    options.CustomSchemaIds(type =>
    {
        if (type.FullName is null)
            return type.Name;

        const string featuresPrefix = "BrilliantSystem.Application.Features.";
        var fullName = type.FullName.Replace("+", ".");
        return fullName.StartsWith(featuresPrefix, StringComparison.Ordinal)
            ? fullName[featuresPrefix.Length..].Replace(".Dtos.", ".")
            : fullName;
    });

    // Allow "Authorize" button in Swagger UI using the JWT bearer token.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token.",
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
            },
            Array.Empty<string>()
        },
    });
});

builder.Services.AddRateLimiter(
        opt =>
        {
            opt.AddFixedWindowLimiter("requestLimit", options =>
            {
                options.PermitLimit = 10;
                options.Window = TimeSpan.FromMinutes(1);
                options.QueueLimit = 0;
            });
        }
    );

// ---------------------------------------------------------------------------
// 2. Application + Infrastructure layers (MediatR, validators, EF, Identity, JWT)
// ---------------------------------------------------------------------------
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ---------------------------------------------------------------------------
// 3. CORS (adjust origins for production)
// ---------------------------------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Apply migrations and seed roles + default admin.
await DbInitializer.InitializeAsync(app.Services);

// ---------------------------------------------------------------------------
// 4. Request pipeline
// ---------------------------------------------------------------------------

// Global exception handling must run before everything else.
app.HandelExceptions();


app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");

// Uploaded attachments live outside wwwroot; expose them read-only under /uploads.
var uploadsRoot = Path.Combine(app.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploadsRoot);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsRoot),
    RequestPath = "/uploads",
    ServeUnknownFileTypes = true,
});

// JWT bearer authentication (validates the token on every request) then
// role/claim-based authorization.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
