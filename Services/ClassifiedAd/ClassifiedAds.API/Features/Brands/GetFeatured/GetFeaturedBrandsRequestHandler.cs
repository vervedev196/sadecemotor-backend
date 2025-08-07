using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Brands.GetFeatured;

public class GetFeaturedBrandsRequestHandler(IBrandRepository brandRepository, IMapper mapper) : IRequestHandler<GetFeaturedBrandsRequest, Response<List<GetFeaturedBrandsResponse>>>
{
    public Task<Response<List<GetFeaturedBrandsResponse>>> Handle(GetFeaturedBrandsRequest request, CancellationToken cancellationToken)
    {
        var brandsSpecification = new GetFeaturedBrandsSpecification(request.CategoryId, "Category");
        var brands = brandRepository.GetAll(brandsSpecification);
        
        var result = mapper.Map<List<GetFeaturedBrandsResponse>>(brands);
        var response = new Response<List<GetFeaturedBrandsResponse>>(result);
        
        return Task.FromResult(response);
    }
}