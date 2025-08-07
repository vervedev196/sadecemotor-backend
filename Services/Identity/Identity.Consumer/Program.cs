using Identity.Consumer.Extensions;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDefaultServices(builder.Configuration)
    .AddDatabase(builder.Configuration)
    .AddEventBus(builder.Configuration);

var host = builder.Build();
host.Run();