using Payments.API.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddDefaultServices(builder.Configuration)
    .AddSharedServices()
    .AddDocumentation(builder.Environment)
    .AddDatabase(builder.Configuration)
    .AddDistributedMemoryCache()
    .AddEventBus(builder.Configuration)
    .AddControllers()
    .AddJson();

builder.Host.AddDefaultConfigurations(builder.Configuration);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

var app = builder.Build();
app.Services.ApplyMigrations();
app.UseCustomExceptionHandler();
if (!app.Environment.IsProduction())
{
    app.UseDocumentation();
}
app.UseCors("Development");
app.MapControllers();

app.MapGet("/", () => Task.FromResult(Results.Ok("Sadece Motor")));

app.Run();