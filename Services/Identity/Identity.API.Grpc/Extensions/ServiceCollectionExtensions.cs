using Identity.Data.Relational;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.FeatureManagement;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Grpc.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("db");
        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention());

        services.AddIdentity<Account, Role>(options =>
            {
                options.SignIn.RequireConfirmedEmail = true;
                options.Tokens.EmailConfirmationTokenProvider = "PasswordlessLoginTotpProvider";
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders()
            .AddPasswordlessLoginTotpTokenProvider();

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

    public static IServiceCollection AddDefaultServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddFeatureManagement();
        services.AddCors(options =>
        {
            options.AddPolicy("Development", policy => policy
                .WithOrigins("http://*.sadecemotor.com;https://*.sadecemotor.com,http://*.momentup.com;https://*.momentup.com;http://localhost:3000")
                .SetIsOriginAllowedToAllowWildcardSubdomains()
                .AllowAnyHeader()
                .AllowAnyOrigin()
                .AllowAnyMethod());
        });
        
        services.AddGrpc();
        services.AddGrpcReflection();

        return services;
    }
    
    public static IServiceCollection SetConstants(this IServiceCollection services, IConfiguration configuration)
    {
        var baseBucketUrl = configuration.GetSection("AWS:S3:BucketUrl").Value;
        StorageConstants.StorageBaseUrl = baseBucketUrl ?? "";

        return services;
    }
}