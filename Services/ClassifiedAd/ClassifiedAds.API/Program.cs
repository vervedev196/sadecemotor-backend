using System.Reflection;
using ClassifiedAds.API.Extensions;
using ClassifiedAds.API.Services.HostedServices;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddDatabase(builder.Configuration)
    .AddDefaultServices(builder.Configuration)
    .AddPolicies()
    .AddAutoMapper(Assembly.GetExecutingAssembly())
    .AddSharedServices()
    .AddDocumentation(builder.Environment)
    .SetConstants(builder.Configuration)
    .AddDistributedMemoryCache()
    .AddOutputCache()
    .AddMemoryCache()
    .AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddJson();

//builder.Services.AddHostedService<BulkMotorcycleDataInsert>();

builder.Host.AddDefaultConfigurations(builder.Configuration);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

var app = builder.Build();
app.Services.ApplyMigrations();
app.UseRouting();
app.UseCustomExceptionHandler();
if (!app.Environment.IsProduction())
{
    app.UseDocumentation();
}
app.UseCors("Development");
app.UseOutputCache();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Task.FromResult(Results.Ok("Sadece Motor")));

app.Run();
