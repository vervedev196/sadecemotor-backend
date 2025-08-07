using Payments.API.Grpc.Extensions;
using Payments.API.Grpc.Services;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddDatabase(builder.Configuration)
    .AddDefaultServices(builder.Configuration)
    .AddGrpc();
builder.Host.AddDefaultConfigurations(builder.Configuration);

#if !DEBUG
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(8081, listenOptions => listenOptions.Protocols = HttpProtocols.Http2);
    options.AddServerHeader = false;
});
#endif

var app = builder.Build();
app.Services.ApplyMigrations();
app.MapGrpcService<PaymentGrpcService>();
app.MapGrpcReflectionService();
app.MapGet("/", () => Task.FromResult(Results.Ok("Sadece Motor")));
app.Run();