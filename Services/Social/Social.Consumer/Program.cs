using Microsoft.Extensions.Hosting;
using Social.Consumer.Extensions;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDefaultServices(builder.Configuration)
    .AddDatabase(builder.Configuration)
    .AddEventBus(builder.Configuration);

var host = builder.Build();
host.Run();