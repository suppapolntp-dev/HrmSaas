using System.Net;
using System.Threading.RateLimiting;
using HrmSaas.Infrastructure;
using HrmSaas.Infrastructure.Options;
using HrmSaas.Infrastructure.Persistence;
using HrmSaas.Infrastructure.Persistence.Seed;
using HrmSaas.WebApi.Middleware;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string? portEnv = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(portEnv))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{portEnv}");
}

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);

string? rawCorsOrigins = builder.Configuration["CorsOptions:AllowedOrigins"]
    ?? Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS");
string[] allowedOrigins = string.IsNullOrWhiteSpace(rawCorsOrigins)
    ? []
    : rawCorsOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
                .WithExposedHeaders("X-XSRF-TOKEN");
        }
    });
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    ProxyOptions? proxyOptions = builder.Configuration
        .GetSection(ProxyOptions.SectionName)
        .Get<ProxyOptions>();

    if (proxyOptions is not null)
    {
        foreach (string proxyIp in proxyOptions.KnownProxies)
        {
            if (IPAddress.TryParse(proxyIp, out IPAddress? parsed))
            {
                options.KnownProxies.Add(parsed);
            }
        }
    }

    if (builder.Configuration.GetValue<bool>("ProxyOptions:TrustAllProxies"))
    {
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
    }
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 4,
                QueueLimit = 0
            }));
    options.AddPolicy("check-in", httpContext =>
        RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: httpContext.User.Identity?.Name ?? httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 4,
                QueueLimit = 0
            }));
});

var app = builder.Build();

bool autoMigrateAndSeed = app.Configuration.GetValue<bool>("AUTO_MIGRATE_AND_SEED");
if (autoMigrateAndSeed || args.Contains("--seed", StringComparer.OrdinalIgnoreCase))
{
    using IServiceScope scope = app.Services.CreateScope();
    var tenantContext = scope.ServiceProvider.GetRequiredService<HrmSaas.Application.Common.Interfaces.ITenantContext>();
    tenantContext.SetTenant(DatabaseSeeder.DemoTenantId);
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (autoMigrateAndSeed)
    {
        await dbContext.Database.MigrateAsync();
    }
    await dbContext.SetTenantRlsSessionAsync();
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync(dbContext);
    Console.WriteLine("Database seeding completed successfully.");
    if (args.Contains("--seed", StringComparer.OrdinalIgnoreCase))
    {
        return;
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Mandatory Middleware Execution Order (plan/02-backend-dotnet.md Section 4)
app.UseForwardedHeaders();
app.UseCors();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.UseMiddleware<RequestCorrelationAndLoggingMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<TenantAndCompanyContextMiddleware>();
app.UseMiddleware<XsrfValidationMiddleware>();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();

app.Run();
