using System.Globalization;
using System.Reflection;
using Amazon.Runtime;
using Amazon.S3;
using ClassifiedAds.Data.ElasticSearch.Extensions;
using FluentValidation;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.FeatureManagement;
using Microsoft.OpenApi.Models;
using SadeceMotor.Shared.Behaviors;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.EntityFramework.Interceptors;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Resolvers;
using SadeceMotor.Shared.Services;
using Social.Data.ElasticSearch.Extensions;
using Social.Data.Relational;

namespace Social.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDefaultServices(this IServiceCollection services, IConfiguration configuration)
    {
        var awsOptions = configuration.GetAWSOptions("AWS:Credentials");
        awsOptions.Credentials = new BasicAWSCredentials(configuration.GetSection("AWS:Credentials:AccessKey").Value, configuration.GetSection("AWS:Credentials:SecretKey").Value);
        services.AddDefaultAWSOptions(awsOptions);
        services.AddAWSService<IAmazonS3>();
        services.AddScoped<IStorage, S3StorageService>();
        services.AddCustomAuthentication();
        services.AddDistributedMemoryCache();
        services.AddMemoryCache();
        services.AddCors(options =>
        {
            options.AddPolicy("Development", policy => policy
                .WithOrigins("http://*.sadecemotor.com;https://*.sadecemotor.com,http://*.momentup.com;https://*.momentup.com;http://localhost:3000")
                .SetIsOriginAllowedToAllowWildcardSubdomains()
                .AllowAnyHeader()
                .AllowAnyOrigin()
                .AllowAnyMethod());
        });
        var redisConnectionString = configuration["Redis:ConnectionString"] ?? string.Empty;
        services.AddSignalR(options => options.EnableDetailedErrors = true)
            .AddStackExchangeRedis(redisConnectionString, config => config.Configuration.ChannelPrefix = "realtime_conversation");
        services.AddEventBus(configuration);
        services.AddFeatureManagement();
        services.AddHttpContextAccessor();
        services.AddFeatureManagement();
        return services;
    }

    public static IServiceCollection AddSharedServices(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddMediatR(options =>
        {
            options.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            options.AddOpenBehavior(typeof(LoggingBehavior<,>), ServiceLifetime.Scoped);
            options.AddOpenBehavior(typeof(CacheBehavior<,>), ServiceLifetime.Scoped);
            options.AddOpenBehavior(typeof(ValidationBehavior<,>), ServiceLifetime.Scoped);
        });

        ValidatorOptions.Global.PropertyNameResolver = SnakeCasePropertyResolver.ResolvePropertyName;
        ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("tr");

        return services;
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("db");
        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(connectionString)
            .AddInterceptors(new SoftDeleteInterceptor()));

        services.Scan(scan => scan.FromAssemblyOf<ApplicationDbContext>()
            .AddClasses(classes => classes.AssignableTo<IRepository>())
            .AsImplementedInterfaces()
            .WithScopedLifetime()
        );

        services.AddSocialElasticSearch(configuration).
            AddElasticSearch(configuration);
        return services;
    }

    public static IServiceCollection AddCustomAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(options =>
            {
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.Authority = ApiConfigurationConstants.IdentityUrl;
                options.Audience = ApiConfigurationConstants.Name;
                options.RequireHttpsMetadata = false;
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];

                        if (!string.IsNullOrEmpty(accessToken))
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });
        services.AddPolicies();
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

    public static IServiceCollection AddDocumentation(this IServiceCollection services,
        IWebHostEnvironment builderEnvironment)
    {
        if (builderEnvironment.IsProduction())
            return services;

        services.AddSwaggerGen(options =>
            {
                options.AddServer(new OpenApiServer
                {
                    Description = ApiConfigurationConstants.Description,
                    Url = ApiConfigurationConstants.SocialUrl
                });
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = ApiConfigurationConstants.DisplayName,
                    Version = "v1",
                });

                options.AddSecurityDefinition(ApiConfigurationConstants.DisplayName, new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.OpenIdConnect,
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    OpenIdConnectUrl = new Uri($"{ApiConfigurationConstants.IdentityUrl}/.well-known/openid-configuration"),
                    Flows = new OpenApiOAuthFlows
                    {
                        Password = new OpenApiOAuthFlow
                        {
                            AuthorizationUrl = new Uri($"{ApiConfigurationConstants.IdentityUrl}/connect/authorize"),
                            TokenUrl = new Uri($"{ApiConfigurationConstants.IdentityUrl}/connect/token"),
                            Scopes = new Dictionary<string, string>
                            {
                                { ApiConfigurationConstants.Name, "Default Role" }
                            }
                        },
                    }
                });

                options.OperationFilter<SwaggerOperationFilter>();
            })
            .AddSwaggerGenNewtonsoftSupport();
        return services;
    }


    public static IServiceCollection AddEventBus(this IServiceCollection services, IConfiguration configuration)
    {
        var host = configuration.GetSection("RabbitMQ:Host").Value;
        var virtualHost = configuration.GetSection("RabbitMQ:VirtualHost").Value ?? string.Empty;
        var username = configuration.GetSection("RabbitMQ:UserName").Value;
        var password = configuration.GetSection("RabbitMQ:Password").Value;
        services.AddMassTransit(configurator =>
        {
            configurator.UsingRabbitMq((context, cfg) =>
            {
                var url = new Uri($"{host}/{virtualHost}");
                cfg.Host(url, hostConfigurator =>
                {
                    hostConfigurator.Username(username);
                    hostConfigurator.Password(password);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }

    public static IServiceCollection SetConstants(this IServiceCollection services, IConfiguration configuration)
    {
        var baseBucketUrl = configuration.GetSection("AWS:S3:BucketUrl").Value;
        StorageConstants.StorageBaseUrl = baseBucketUrl ?? "";

        return services;
    }
}