using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using MediatR;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandModels.GetAll;

public class GetAllBrandModelsRequestHandler(IBrandModelRepository brandModelRepository, IElasticClassifiedAdRepository elasticClassifiedAdRepository, IMapper mapper) : IRequestHandler<GetAllBrandModelsRequest, Response<List<GetAllBrandModelsResponse>>>
{
    public async Task<Response<List<GetAllBrandModelsResponse>>> Handle(GetAllBrandModelsRequest request, CancellationToken cancellationToken)
    {
        BaseSpecification<BrandModel> specification;
        
        if (request.OnlyListingBrandModels)
        {
            var elasticCityResponse = await elasticClassifiedAdRepository.GetActiveBrandModels(request.BrandId, cancellationToken);
            var brandModelIds = elasticCityResponse.Aggregations.Terms("brand_model_ids")?.Buckets;
            
            if(brandModelIds != null)
            {
                specification = new GetBrandModelByIdSpecification(brandModelIds.Select(x => Guid.Parse(x.Key)).ToList(), "Brand", "Brand.Category");
            }
            else
            {
                specification = new GetBrandModelsByBrandIdSpecification(request.BrandId, "Brand", "Brand.Category");
            }
        }
        else
        {
            specification = new GetBrandModelsByBrandIdSpecification(request.BrandId, "Brand", "Brand.Category");
        }
        
        var brandModels = brandModelRepository.GetAll(specification);

        var result = mapper.Map<List<GetAllBrandModelsResponse>>(brandModels);
        var response = new Response<List<GetAllBrandModelsResponse>>(result);

        return response;
    }
}