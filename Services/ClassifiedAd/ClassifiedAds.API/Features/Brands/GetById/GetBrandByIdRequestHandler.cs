using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Brands.GetById;

public class GetBrandByIdRequestHandler(IBrandRepository brandRepository, IMapper mapper) : IRequestHandler<GetBrandByIdRequest, Response<GetBrandByIdResponse>>
{
    public Task<Response<GetBrandByIdResponse>> Handle(GetBrandByIdRequest request, CancellationToken cancellationToken)
    {
        var brandSpecification = new GetBrandByIdSpecification(request.BrandId, "Models");
        var brand = brandRepository.Get(brandSpecification);

        if (brand == null)
        {
            throw new BrandNotFoundException(ErrorMessages.BrandNotFound);
        }
        
        var result = mapper.Map<GetBrandByIdResponse>(brand);
        var response = new Response<GetBrandByIdResponse>(result);
        return Task.FromResult(response);
    }
}