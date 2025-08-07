using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Elders.RedLock;
using FluentValidation;
using Identity.API.IdentityOverrides;
using Identity.API.Services;
using Identity.API.Services.ExternalLogin;
using Identity.Data.ElasticSearch.Extensions;
using Identity.Data.Relational;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Identity;
using IdentityServer4.Services;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.FeatureManagement;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SadeceMotor.Shared.Behaviors;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.EntityFramework.Services;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Messaging.JetIYS;
using SadeceMotor.Shared.Messaging.JetSMS;
using SadeceMotor.Shared.Resolvers;
using SadeceMotor.Shared.Services;
using SadeceMotor.Shared.Services.Aytemiz;
using SadeceMotor.Shared.Services.Eids;
using SadeceMotor.Shared.Services.Insider;
using IdentityServerConstants = IdentityServer4.IdentityServerConstants;

namespace Identity.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSharedServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddMediatR(options =>
        {
            options.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            options.AddOpenBehavior(typeof(LoggingBehavior<,>), ServiceLifetime.Scoped);
            options.AddOpenBehavior(typeof(CacheBehavior<,>), ServiceLifetime.Scoped);
            options.AddOpenBehavior(typeof(ValidationBehavior<,>), ServiceLifetime.Scoped);
        });
        services.AddHttpContextAccessor();
        services.AddFeatureManagement();

        ValidatorOptions.Global.PropertyNameResolver = SnakeCasePropertyResolver.ResolvePropertyName;
        ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("tr");
        return services;
    }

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
            .AddUserStore<CustomUserStore>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders()
            .AddPasswordlessLoginTotpTokenProvider();

        services.Scan(scan => scan.FromAssemblyOf<ApplicationDbContext>()
            .AddClasses(classes => classes.AssignableTo<IRepository>())
            .AsImplementedInterfaces()
            .WithScopedLifetime()
        );
        services.AddElasticSearch(configuration);
        return services;
    }

    public static IServiceProvider ApplyMigrations(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        using var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (dbContext.Database.GetPendingMigrations().Any()) dbContext.Database.Migrate();

        return services;
    }

    public static IServiceCollection AddDefaultServices(this IServiceCollection services, IConfiguration configuration)
    {
        var awsOptions = configuration.GetAWSOptions("AWS:Credentials");
        awsOptions.Credentials = new BasicAWSCredentials(configuration.GetSection("AWS:Credentials:AccessKey").Value,
            configuration.GetSection("AWS:Credentials:SecretKey").Value);
        awsOptions.Region = RegionEndpoint.EUCentral1;

        services.AddHttpClient();
        services.AddDefaultAWSOptions(awsOptions);
        services.AddAWSService<IAmazonS3>();
        services.AddScoped<IEmailService, InsiderEmailService>();
        services.AddScoped<IInsiderClient, InsiderClient>();
        services.AddScoped<ISmsService, JetSmsSender>();
        services.AddScoped<IStorage, S3StorageService>();
        services.AddScoped<IEidsClient, EidsClient>();
        services.AddScoped<IJetIYSCommunicationPermission, JetIYSCommunicationPermission>();
        services.AddScoped<IGoogleReCaptchaService, GoogleReCaptchaService>();
        services.AddFeatureManagement();
        services.AddCustomAuthentication(configuration);
        services.AddCors(options =>
        {
            options.AddPolicy("Development", policy => policy
                .WithOrigins(
                    "http://*.sadecemotor.com;https://*.sadecemotor.com,http://*.momentup.com;https://*.momentup.com;http://localhost:3000")
                .SetIsOriginAllowedToAllowWildcardSubdomains()
                .AllowAnyHeader()
                .AllowAnyOrigin()
                .AllowAnyMethod());
        });

        services.AddMemoryCache();
        services.AddGrpc();
        services.AddGrpcReflection();
        services.AddEventBus(configuration);
        services.Configure<List<ExternalLoginSettingModel>>(configuration.GetSection("ExternalLogin"));
        services.Configure<RedLockOptions>(configuration.GetSection("Redis"));

        services.AddScoped(typeof(IExternalCommunicationLogger<>), typeof(OutgoingRequestLogService<>));
        services.AddAytemizIntegration(configuration);
        
        return services;
    }

    public static IServiceCollection AddCustomAuthentication(this IServiceCollection services,
        IConfiguration configuration)
    {
        const string pemString =
            "MHcCAQEEIHUXwYGpenUxkRQQMf/YVI1RDGRdqpIVxmiW9+9IU5SwoAoGCCqGSM49AwEHoUQDQgAEfQI2a//6mBJrAdt1kwuB2Ba3lqsy5ngEBcGNWvadLw8EzFWiEuxK6rraxzZS0zX3+fLIJJ/c4ZVuUg04rQj/Hg==";
        var pemBytes = Convert.FromBase64String(pemString);
        var ecdsa = ECDsa.Create();
        ecdsa.ImportECPrivateKey(pemBytes, out _);
        var securityKey = new ECDsaSecurityKey(ecdsa) { KeyId = "74e69b4b3ecba5c73dc947fc92ba8d82" };
        var redisConnectionString = configuration["Redis:ConnectionString"] ?? string.Empty;

        services.AddIdentityServer()
            .AddDistributedRedisCache(redisConnectionString, "Identity")
            .AddSigningCredential(securityKey, IdentityServerConstants.ECDsaSigningAlgorithm.ES256)
            .AddInMemoryApiScopes(InMemoryApiConfiguration.Scopes)
            .AddInMemoryApiResources(InMemoryApiConfiguration.Resources)
            .AddInMemoryClients(InMemoryApiConfiguration.Clients)
            .AddResourceOwnerValidator<ResourceOwnerPasswordValidator>()
            .AddExtensionGrantValidator<ExternalGrantValidator>()
            .AddProfileService<ProfileService>()
            .AddCustomTokenRequestValidator<CustomTokenResponseGenerator>();

        services.AddSingleton<ICorsPolicyService>(container =>
        {
            var logger = container.GetRequiredService<ILogger<DefaultCorsPolicyService>>();
            return new DefaultCorsPolicyService(logger)
            {
                AllowAll = true
            };
        });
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
            });
        services.AddPolicies();
        return services;
    }

    public static IServiceCollection AddDocumentation(this IServiceCollection services,
        IWebHostEnvironment builderEnvironment)
    {
        if (builderEnvironment.IsProduction())
            return services;

        services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = ApiConfigurationConstants.DisplayName,
                    Version = "v1"
                });

                options.AddSecurityDefinition(ApiConfigurationConstants.DisplayName, new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.OpenIdConnect,
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    OpenIdConnectUrl =
                        new Uri($"{ApiConfigurationConstants.IdentityUrl}/.well-known/openid-configuration"),
                    Flows = new OpenApiOAuthFlows
                    {
                        ClientCredentials = new OpenApiOAuthFlow
                        {
                            AuthorizationUrl = new Uri($"{ApiConfigurationConstants.IdentityUrl}/connect/authorize"),
                            TokenUrl = new Uri($"{ApiConfigurationConstants.IdentityUrl}/connect/token"),
                            Scopes = new Dictionary<string, string>
                            {
                                { ApiConfigurationConstants.Name, "Default Role" }
                            }
                        }
                    }
                });

                options.OperationFilter<SwaggerOperationFilter>();
            })
            .AddSwaggerGenNewtonsoftSupport();
        return services;
    }

    public static IServiceCollection SetConstants(this IServiceCollection services, IConfiguration configuration)
    {
        var baseBucketUrl = configuration.GetSection("AWS:S3:BucketUrl").Value;
        StorageConstants.StorageBaseUrl = baseBucketUrl ?? "";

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
}