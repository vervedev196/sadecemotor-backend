using Serilog;

namespace Identity.API.Grpc.Extensions;

public static class HostBuilderExtensions
{
    public static ConfigureHostBuilder AddDefaultConfigurations(this ConfigureHostBuilder host, IConfiguration configuration)
    {
        host.UseSerilog((context, loggerConfiguration) => loggerConfiguration.ReadFrom.Configuration(configuration));
        Serilog.Debugging.SelfLog.Enable(Console.Error);
        return host;
    }
}