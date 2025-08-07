using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetComparisonBrands;

public class GetComparisonBrandsRequestHandler(IMotorcycleRepository motorcycleRepository, IMapper mapper) : IRequestHandler<GetComparisonBrandsRequest, Response<List<GetComparisonBrandsResponse>>>
{
    public async Task<Response<List<GetComparisonBrandsResponse>>> Handle(GetComparisonBrandsRequest request, CancellationToken cancellationToken)
    {
        var brands = await motorcycleRepository.GetMotorcycleBrands();
        
        var result = mapper.Map<List<GetComparisonBrandsResponse>>(brands);
        var response = new Response<List<GetComparisonBrandsResponse>>(result);
        
        return response;
    }
}