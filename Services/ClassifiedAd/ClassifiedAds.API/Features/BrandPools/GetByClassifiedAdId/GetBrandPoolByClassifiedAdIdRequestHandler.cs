using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandPools;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandPools.GetByClassifiedAdId;

public class GetBrandPoolByClassifiedAdIdRequestHandler(IBrandPoolRepository brandPoolRepository, IMapper mapper)
    : IRequestHandler<GetBrandPoolByClassifiedAdIdRequest, Response<GetBrandPoolByClassifiedAdIdResponse>>
{
    public Task<Response<GetBrandPoolByClassifiedAdIdResponse>> Handle(GetBrandPoolByClassifiedAdIdRequest request, CancellationToken cancellationToken)
    {
        var brandPoolSpecification = new GetBrandPoolByClassifiedAdIdSpecification(request.ClassifiedAdId, false);
        var brandPool = brandPoolRepository.Get(brandPoolSpecification);

        if (brandPool == null)
        {
            throw new BrandPoolNotFoundException(ErrorMessages.BrandPoolNotFound);
        }

        var result = mapper.Map<GetBrandPoolByClassifiedAdIdResponse>(brandPool);
        var response = new Response<GetBrandPoolByClassifiedAdIdResponse>(result);

        return Task.FromResult(response);
    }
}