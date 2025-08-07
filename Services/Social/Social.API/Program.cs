using Social.API.Extensions;
using Social.API.Hubs.Conversations;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDefaultServices(builder.Configuration)
    .AddSharedServices()
    .AddDatabase(builder.Configuration)
    .AddDocumentation(builder.Environment)
    .SetConstants(builder.Configuration)
    .AddControllers()
    .AddJson();

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 100 * 1024 * 1024;
    options.AddServerHeader = false;
});

builder.Host.AddDefaultConfigurations(builder.Configuration);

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
app.MapHub<ConversationHub>("hubs/conversation");

app.MapGet("/", () => Task.FromResult(Results.Ok("Sadece Motor")));

app.Run();