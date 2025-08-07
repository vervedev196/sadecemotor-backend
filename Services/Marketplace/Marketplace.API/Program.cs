using Marketplace.API.Extensions;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDefaultServices(builder.Configuration)
    .AddSharedServices()
    .AddDatabase(builder.Configuration)
    .AddAutoMapper(Assembly.GetExecutingAssembly())
    .AddDocumentation(builder.Environment)
    .SetConstants(builder.Configuration)
    .AddDistributedMemoryCache()
    .AddControllers()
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

app.MapGet("/", () => Task.FromResult(Results.Ok("Sadece Motor")));

app.Run();