using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Motorcycles;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Motorcycles.GetById;

public class GetMotorcycleByIdRequestHandler(IMotorcycleRepository motorcycleRepository, IMapper mapper)
    : IRequestHandler<GetMotorcycleByIdRequest, Response<GetMotorcycleByIdResponse>>
{
    public Task<Response<GetMotorcycleByIdResponse>> Handle(GetMotorcycleByIdRequest request,
        CancellationToken cancellationToken)
    {
        var motorcycleSpecification = new GetMotorcycleByIdSpecification(request.MotorcycleId, "Brand", "BrandModel", "MetadataTypeValues");
        var motorcycle = motorcycleRepository.Get(motorcycleSpecification);

        if (motorcycle == null)
        {
            throw new MotorcycleNotFoundException(ErrorMessages.MotorcycleNotFound);
        }

        var result = mapper.Map<GetMotorcycleByIdResponse>(motorcycle);
        var response = new Response<GetMotorcycleByIdResponse>(result);
        return Task.FromResult(response);
    }
}