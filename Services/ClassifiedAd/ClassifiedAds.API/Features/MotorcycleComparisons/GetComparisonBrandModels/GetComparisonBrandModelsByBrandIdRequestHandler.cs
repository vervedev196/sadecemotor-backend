using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetComparisonBrandModels;

public class GetComparisonBrandModelsByBrandIdRequestHandler(IMotorcycleRepository motorcycleRepository, IMapper mapper) : IRequestHandler<GetComparisonBrandModelsByBrandIdRequest, Response<List<GetComparisonBrandModelsByBrandIdResponse>>>
{
    public async Task<Response<List<GetComparisonBrandModelsByBrandIdResponse>>> Handle(GetComparisonBrandModelsByBrandIdRequest request, CancellationToken cancellationToken)
    {
        var brandModels = await motorcycleRepository.GetMotorcycleBrandModels(request.BrandId);
        
        var result = mapper.Map<List<GetComparisonBrandModelsByBrandIdResponse>>(brandModels);
        var response = new Response<List<GetComparisonBrandModelsByBrandIdResponse>>(result);
        
        return response;
    }
}