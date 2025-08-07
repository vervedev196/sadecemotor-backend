using Elasticsearch.Net;
using Identity.Data.ElasticSearch.Constants;
using Identity.Data.ElasticSearch.Interfaces;
using Identity.Data.ElasticSearch.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nest;

namespace Identity.Data.ElasticSearch.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddElasticSearch(this IServiceCollection services, IConfiguration configuration)
    {
        var uri = new Uri(configuration["ElasticSearch:Url"]);
        var pool = new SingleNodeConnectionPool(uri);
        var connectionSettings = new ConnectionSettings(pool)
            .DefaultIndex(EntityConstants.Account)
            .DisableDirectStreaming();
        var client = new ElasticClient(connectionSettings);
        
        services.AddSingleton(client);
        services.AddScoped<IElasticAccountRepository, ElasticAccountRepository>();
        services.AddScoped<IElasticBusinessAccountRepository, ElasticBusinessAccountRepository>();
        services.AddScoped<IElasticAccountActionLogRepository, ElasticAccountActionLogRepository>();
        return services;
    }
}