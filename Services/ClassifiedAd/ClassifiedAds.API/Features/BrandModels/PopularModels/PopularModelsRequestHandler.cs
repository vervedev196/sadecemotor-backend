using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandModels.PopularModels;

public class PopularModelsRequestHandler(IBrandModelRepository brandModelRepository, IMapper mapper) : IRequestHandler<PopularModelsRequest, Response<List<PopularModelsResponse>>>
{
    public Task<Response<List<PopularModelsResponse>>> Handle(PopularModelsRequest request, CancellationToken cancellationToken)
    {
        List<BrandModel> brandModels = new();
        if (request.BrandId == null)
        {
            var brandModelSpecification = new GetBrandModelByCategoryIdSpecification(request.CategoryType, "Brand", "Brand.Category");
            brandModels = brandModelRepository.GetAll(brandModelSpecification).ToList();
        }
        else
        {
            var brandModelSpecification = new GetBrandModelsByBrandIdSpecification(request.BrandId.Value, "Brand", "Brand.Category");
            brandModels = brandModelRepository.GetAll(brandModelSpecification).ToList();
        }
        
        var result = mapper.Map<List<PopularModelsResponse>>(brandModels);
        result = result.Where(p => !string.IsNullOrWhiteSpace(p.ImageUrl)).ToList();
        return Task.FromResult(new Response<List<PopularModelsResponse>>(result));
    }
}