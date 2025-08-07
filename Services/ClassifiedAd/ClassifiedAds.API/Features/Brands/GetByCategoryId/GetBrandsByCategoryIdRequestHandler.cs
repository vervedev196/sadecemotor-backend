using AutoMapper;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using MediatR;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Brands.GetByCategoryId;

public class GetBrandsByCategoryIdRequestHandler(IBrandRepository brandRepository, IElasticClassifiedAdRepository elasticClassifiedAdRepository, IMapper mapper) : IRequestHandler<GetBrandsByCategoryIdRequest, Response<List<GetBrandsByCategoryIdResponse>>>
{
    public async Task<Response<List<GetBrandsByCategoryIdResponse>>> Handle(GetBrandsByCategoryIdRequest request, CancellationToken cancellationToken)
    {
        BaseSpecification<Brand> specification;
        if (request.OnlyListingBrands)
        {
            var brandsByActiveClassifiedAds = await elasticClassifiedAdRepository.GetActiveBrands(request.CategoryId, cancellationToken);
            var brandIds = brandsByActiveClassifiedAds.Aggregations.Terms("brand_ids")?.Buckets;
            if (brandIds != null)
            {
                specification = new GetBrandByIdSpecification(brandIds.Select(x => Guid.Parse(x.Key)).ToList(), "Category");
            }
            else
            {
                specification = new GetBrandsByCategoryIdSpecification(request.CategoryId, "Category");
            }
        }
        else
        {
            specification = new GetBrandsByCategoryIdSpecification(request.CategoryId, "Category");
        }
        
        var brands = brandRepository.GetAll(specification);
        
        var result = mapper.Map<List<GetBrandsByCategoryIdResponse>>(brands);
        var response = new Response<List<GetBrandsByCategoryIdResponse>>(result);
        
        return response;
    }
}