using System.Globalization;
using System.Reflection;
using FluentValidation;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.FeatureManagement;
using Microsoft.OpenApi.Models;
using Payments.API.Consumer.EInvoice;
using Payments.API.Consumer.Payment;
using Payments.API.Services.HangiKredi;
using Payments.API.Services.ParamPos;
using Payments.Consumer.Services.Invoice;
using Payments.Data.Relational;
using SadeceMotor.Shared.Behaviors;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.EntityFramework.Services;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Resolvers;
using SadeceMotor.Shared.Services;
using SadeceMotor.Shared.Services.Aytemiz;
using SadeceMotor.Shared.Services.MsuPayment;

namespace Payments.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDefaultServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddGrpc();
        services.AddGrpcReflection();
        services.AddCustomAuthentication();
        services.Configure<ParamPosAuth>(configuration.GetSection("ParamPosConfig"));
        services.Configure<InvoiceOptions>(configuration.GetSection("Invoice"));
        services.Configure<HangiKrediConfig>(configuration.GetSection("HangiKrediConfig"));
        services.AddCors(options =>
        {
            options.AddPolicy("Development", policy => policy
                .WithOrigins("http://*.sadecemotor.com;https://*.sadecemotor.com,http://*.momentup.com;https://*.momentup.com;http://localhost:3000")
                .SetIsOriginAllowedToAllowWildcardSubdomains()
                .AllowAnyHeader()
                .AllowAnyOrigin()
                .AllowAnyMethod());
        });
        services.AddMemoryCache();
        services.AddHttpContextAccessor();
        services.AddFeatureManagement();

        services.AddHttpClient();
        services.AddScoped<IContentApiServiceClient, ContentApiServiceClient>();
        var environment = configuration.GetSection("ASPNETCORE_ENVIRONMENT").Value;
        services.AddScoped<IHangiKrediService, HangiKrediService>();
        if (environment != "Production")
        {
            services.AddSingleton<IEdmInvoiceService, EdmInvoiceTestService>();
        }
        else
        {
            services.AddSingleton<IEdmInvoiceService, EdmInvoiceProductionService>();
        }

        #region AytemizRegion
        
        services.AddScoped(typeof(IExternalCommunicationLogger<>), typeof(OutgoingRequestLogService<>));
        services.AddAytemizIntegration(configuration);
        services.AddMsuPaymentIntegration(configuration);
        #endregion
        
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
                    Url = ApiConfigurationConstants.PaymentUrl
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

    public static IServiceCollection AddEventBus(this IServiceCollection services, IConfiguration configuration)
    {
        var host = configuration.GetSection("RabbitMQ:Host").Value;
        var virtualHost = configuration.GetSection("RabbitMQ:VirtualHost").Value;
        var username = configuration.GetSection("RabbitMQ:UserName").Value;
        var password = configuration.GetSection("RabbitMQ:Password").Value;

        services.AddMassTransit(configurator =>
        {
            configurator.AddConsumer<GenerateInvoiceConsumer, GenerateInvoiceConsumerDefinition>();
            configurator.AddConsumer<CoursePaymentConsumer, CoursePaymentConsumerDefinition>();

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
            });
        services.AddAuthorization();
        return services;
    }
}