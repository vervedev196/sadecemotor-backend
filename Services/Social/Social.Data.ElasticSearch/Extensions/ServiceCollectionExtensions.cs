using Elasticsearch.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nest;
using Social.Data.ElasticSearch.Constants;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.ElasticSearch.Repositories;

namespace Social.Data.ElasticSearch.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSocialElasticSearch(this IServiceCollection services, IConfiguration configuration)
    {
        var uri = new Uri(configuration["ElasticSearch:Url"]);
        var pool = new SingleNodeConnectionPool(uri);
        var connectionSettings = new ConnectionSettings(pool)
            .DefaultIndex(EntityConstants.Post)
            .DisableDirectStreaming();
        var client = new ElasticClient(connectionSettings);
        
        services.AddSingleton(client);
        services.AddScoped<IElasticPostRepository, ElasticPostRepository>();
        services.AddScoped<IElasticCommunityRepository, ElasticCommunityRepository>();
        services.AddScoped<IElasticEventRepository, ElasticEventRepository>();
        return services;
    }
}