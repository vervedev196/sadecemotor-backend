using System.Reflection;
using Management.API.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services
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
//app.MapGrpcReflectionService();
app.MapGet("/", () => Task.FromResult(Results.Ok("Sadece Motor")));

app.Run();