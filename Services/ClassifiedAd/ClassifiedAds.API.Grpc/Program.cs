using ClassifiedAds.API.Grpc.Extensions;
using ClassifiedAds.API.Grpc.Services;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDatabase(builder.Configuration)
    .AddDefaultServices(builder.Configuration)
    .SetConstants(builder.Configuration)
    .AddDistributedMemoryCache()
    .AddMemoryCache();

builder.Host.AddDefaultConfigurations(builder.Configuration);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

#if !DEBUG
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(8081, listenOptions => listenOptions.Protocols = HttpProtocols.Http2);
});
#endif

var app = builder.Build();
app.Services.ApplyMigrations();
app.MapGrpcService<ClassifiedAdGrpcService>();
app.MapGrpcReflectionService();
app.MapGet("/", () => Task.FromResult(Results.Ok("Sadece Motor")));

app.Run();