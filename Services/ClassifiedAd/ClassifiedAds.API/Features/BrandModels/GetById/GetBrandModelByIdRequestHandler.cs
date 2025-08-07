using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandModels.GetById;

public class GetBrandModelByIdRequestHandler(IBrandModelRepository brandModelRepository, IMapper mapper) : IRequestHandler<GetBrandModelByIdRequest, Response<GetBrandModelByIdResponse>>
{
    public Task<Response<GetBrandModelByIdResponse>> Handle(GetBrandModelByIdRequest request, CancellationToken cancellationToken)
    {
        var brandModelsSpecification = new GetBrandModelByIdSpecification(request.BrandModelId);
        var brandModels = brandModelRepository.Get(brandModelsSpecification);

        var result = mapper.Map<GetBrandModelByIdResponse>(brandModels);
        var response = new Response<GetBrandModelByIdResponse>(result);

        return Task.FromResult(response);
    }
}