using System.Reflection;
using Identity.API.Extensions;
using OpenTelemetry.Metrics;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddDatabase(builder.Configuration)
    .AddDefaultServices(builder.Configuration)
    .AddAutoMapper(Assembly.GetExecutingAssembly())
    .AddSharedServices()
    .AddDocumentation(builder.Environment)
    .SetConstants(builder.Configuration)
    .AddDistributedMemoryCache()
    .AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddJson();

//builder.Services.AddHostedService<IysPermissionChecker>();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
});

builder.Host.AddDefaultConfigurations(builder.Configuration);
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MinRequestBodyDataRate = new MinDataRate(bytesPerSecond: 100, gracePeriod: TimeSpan.FromSeconds(10));
    options.AddServerHeader = false;
});
builder.Services.AddOpenTelemetry().WithMetrics(x =>
{
    x.AddPrometheusExporter();

    x.AddMeter(
        "Microsoft.AspNetCore",
        "Microsoft.AspNetCore.Hosting",
        "Microsoft.AspNetCore.Server.Kestrel",
        "Identity"
    );
    x.AddView("http.server.request.duration",
        new ExplicitBucketHistogramConfiguration
        {
            Boundaries =
            [
                0,
                0.005,
                0.01,
                0.025,
                0.05,
                0.075,
                0.1,
                0.25,
                0.5,
                0.75,
                1,
                2.5,
                5,
                7.5,
                10
            ]
        });
});
builder.Services.AddHttpLogging(o => o.LoggingFields = HttpLoggingFields.All);

var app = builder.Build();
app.Services.ApplyMigrations();
app.UseForwardedHeaders();
app.UseOpenTelemetryPrometheusScrapingEndpoint();
app.UseRouting();
app.UseHttpLogging();
app.UseCustomExceptionHandler();
if (!app.Environment.IsProduction())
{
    app.UseDocumentation();
}
app.UseCors("Development");
app.UseAuthentication();
app.UseAuthorization();
app.UseIdentityServer();
app.MapControllers();

app.MapGet("/", () => Task.FromResult(Results.Ok("Sadece Motor")));

app.Run();