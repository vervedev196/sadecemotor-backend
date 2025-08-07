using System.Reflection;
using Notifications.API.Extensions;
using Notifications.API.Workers;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddDatabase(builder.Configuration)
    .AddDefaultServices(builder.Configuration)
    .AddAutoMapper(Assembly.GetExecutingAssembly())
    .AddSharedServices()
    .AddDocumentation(builder.Environment)
    .SetConstants(builder.Configuration)
    .AddDistributedMemoryCache()
    .AddMemoryCache()
    .AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddJson();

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
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGrpcReflectionService();
app.MapGet("/", () => Task.FromResult(Results.Ok("Sadece Motor")));

app.Run();