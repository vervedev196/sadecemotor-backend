using System.Text;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace SadeceMotor.Shared.Behaviors;

public class CacheBehavior<TRequest, TResponse>(IMemoryCache cache, IConfiguration configuration) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is not ICacheableRequest cacheRequest)
        {
            return await next();
        }
        
        if (cacheRequest.Bypassed)
        {
            return await next();
        }

        var bytes = cache.Get<byte[]>(cacheRequest.Key);
        TResponse response;

        if (bytes == null)
        {
            response = await next();
            if (!cacheRequest.Expiration.HasValue)
            {
                var expiration = configuration.GetValue<int?>("Cache:Expiration") ?? 5;
                cacheRequest.Expiration = TimeSpan.FromMinutes(expiration);
            }
            
            var options = new MemoryCacheEntryOptions
            {
                SlidingExpiration = cacheRequest.Expiration,
                AbsoluteExpirationRelativeToNow = cacheRequest.AbsoluteExpirationRelativeToNow
            };
            var data = Encoding.Default.GetBytes(JsonConvert.SerializeObject(response));
            cache.Set(cacheRequest.Key, data, options);
            return response;
        }

        response = JsonConvert.DeserializeObject<TResponse>(Encoding.Default.GetString(bytes));
        return response;
    }
}