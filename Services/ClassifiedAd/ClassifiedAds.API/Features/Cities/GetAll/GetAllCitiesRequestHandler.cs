using AutoMapper;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using MediatR;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Cities.GetAll;

public class GetAllCitiesRequestHandler(ICityRepository cityRepository, IElasticClassifiedAdRepository elasticClassifiedAdRepository, IMapper mapper) : IRequestHandler<GetAllCitiesRequest, Response<List<GetAllCitiesResponse>>>
{
    public async Task<Response<List<GetAllCitiesResponse>>> Handle(GetAllCitiesRequest request, CancellationToken cancellationToken)
    {
        BaseSpecification<City> specification;
        
        if (request is { BrandId: not null })
        {
            var elasticCityResponse = await elasticClassifiedAdRepository.GetActiveBrandModelCities(request.BrandId.Value, request.BrandModelId, cancellationToken);
            var cityIds = elasticCityResponse.Aggregations.Terms("city_ids")?.Buckets;
            
            if(cityIds != null && cityIds.Count != 0)
            {
                specification = new GetCityByIdSpecification(cityIds.Select(x => Guid.Parse(x.Key)).ToList());
            }
            else
            {
                specification = new GetAllCitiesSpecification();
            }
        }
        else
        {
            specification = new GetAllCitiesSpecification();
        }
        
        var cities = cityRepository.GetAll(specification);
        
        var result = mapper.Map<List<GetAllCitiesResponse>>(cities);
        var response = new Response<List<GetAllCitiesResponse>>(result);
        
        return response;
    }
}