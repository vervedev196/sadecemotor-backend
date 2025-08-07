using Elasticsearch.Net;
using Management.Data.ElasticSearch.Constants;
using Management.Data.ElasticSearch.Interfaces;
using Management.Data.ElasticSearch.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nest;

namespace Management.Data.ElasticSearch.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddManagementElasticSearch(this IServiceCollection services, IConfiguration configuration)
    {
        var uri = new Uri(configuration["ElasticSearch:Url"]);
        var pool = new SingleNodeConnectionPool(uri);
        var connectionSettings = new ConnectionSettings(pool)
            .DefaultIndex(EntityConstants.AuditLog)
            .DisableDirectStreaming();
        var client = new ElasticClient(connectionSettings);
        
        services.AddSingleton(client);
        services.AddScoped<IElasticAuditLogRepository, ElasticAuditLogRepository>();
        return services;
    }
}