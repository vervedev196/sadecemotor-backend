using Microsoft.EntityFrameworkCore;
using Payments.Data.Relational;
using SadeceMotor.Shared.Interfaces;

namespace Payments.API.Grpc.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDefaultServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddGrpc();
        services.AddGrpcReflection();
        services.AddCors(options =>
        {
            options.AddPolicy("Development", policy => policy
                .WithOrigins("http://*.sadecemotor.com;https://*.sadecemotor.com,http://*.momentup.com;https://*.momentup.com;http://localhost:3000")
                .SetIsOriginAllowedToAllowWildcardSubdomains()
                .AllowAnyHeader()
                .AllowAnyOrigin()
                .AllowAnyMethod());
        });
        return services;
    }
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("db");
        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(connectionString));

        services.Scan(scan => scan.FromAssemblyOf<ApplicationDbContext>()
            .AddClasses(classes => classes.AssignableTo<IRepository>())
            .AsImplementedInterfaces()
            .WithScopedLifetime()
        );
        return services;
    }
    
    public static IServiceProvider ApplyMigrations(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        using var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            dbContext.Database.Migrate();
        }

        return services;
    }
}