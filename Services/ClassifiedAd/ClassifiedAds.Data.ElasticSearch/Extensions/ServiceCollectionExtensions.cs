using Elasticsearch.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nest;
using ClassifiedAds.Data.ElasticSearch.Constants;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.ElasticSearch.Repositories;

namespace ClassifiedAds.Data.ElasticSearch.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddElasticSearch(this IServiceCollection services, IConfiguration configuration)
    {
        var uri = new Uri(configuration["ElasticSearch:Url"]);
        var pool = new SingleNodeConnectionPool(uri);
        var connectionSettings = new ConnectionSettings(pool)
            .DefaultIndex(EntityConstants.ClassifiedAd)
            .DisableDirectStreaming();
        var client = new ElasticClient(connectionSettings);
        
        services.AddSingleton(client);
        services.AddScoped<IElasticClassifiedAdRepository, ElasticClassifiedAdRepository>();
        services.AddScoped<IElasticFilterSlugRepository, ElasticFilterSlugRepository>();
        return services;
    }
}