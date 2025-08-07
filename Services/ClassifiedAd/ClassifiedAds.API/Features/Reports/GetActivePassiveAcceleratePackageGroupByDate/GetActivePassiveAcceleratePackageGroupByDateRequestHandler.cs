using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Reports.GetActivePassiveAcceleratePackageGroupByDate;

public class GetActivePassiveAcceleratePackageGroupByDateRequestHandler(IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository, IMapper mapper, IMemoryCache cache) : IRequestHandler<GetActivePassiveAcceleratePackageGroupByDateRequest, Response<List<GetActivePassiveAcceleratePackageGroupByDateResponse>>>
{
    public Task<Response<List<GetActivePassiveAcceleratePackageGroupByDateResponse>>> Handle(GetActivePassiveAcceleratePackageGroupByDateRequest request, CancellationToken cancellationToken)
    {
        var cacheKey = $"caapr_{request.DateGroup}_{request.StartDate.ToString()}_{request.EndDate.ToString()}";
        if (cache.TryGetValue(cacheKey, out Response<List<GetActivePassiveAcceleratePackageGroupByDateResponse>> cachedValue))
        {
            return Task.FromResult(cachedValue);
        }

        var activePassiveAcceleratePackageGroupByDate = classifiedAdAcceleratePackageRepository.GetAcceleratePackagesGroupByDate(request.DateGroup, request.StartDate, request.EndDate);

        var result = mapper.Map<List<GetActivePassiveAcceleratePackageGroupByDateResponse>>(activePassiveAcceleratePackageGroupByDate);
        var response = new Response<List<GetActivePassiveAcceleratePackageGroupByDateResponse>>(result);

        cache.Set(cacheKey, response, new MemoryCacheEntryOptions() { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(60) });

        return Task.FromResult(response);
    }
}