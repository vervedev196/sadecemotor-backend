using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleMetadataTypeValues;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.GetById;

public class GetMotorcycleMetadataTypeValuesByIdRequestHandler(
    IMotorcycleMetadataTypeValueRepository motorcycleMetadataTypeValueRepository,
    IMapper mapper)
    : IRequestHandler<GetMotorcycleMetadataTypeValuesByIdRequest, Response<GetMotorcycleMetadataTypeValuesByIdResponse>>
{
    public Task<Response<GetMotorcycleMetadataTypeValuesByIdResponse>> Handle(
        GetMotorcycleMetadataTypeValuesByIdRequest request, CancellationToken cancellationToken)
    {
        var getMotorcycleMetadataTypeValuesByIdSpecification =
            new GetMotorcycleMetadataTypeValuesByIdSpecification(request.Id, "Motorcycle", "Motorcycle.Brand",
                "Motorcycle.BrandModel", "Motorcycle.BrandModel.VehicleType", "MetadataType", "MetadataValue");
        var motorcycleMetadataTypeValue =
            motorcycleMetadataTypeValueRepository.Get(getMotorcycleMetadataTypeValuesByIdSpecification);

        var result = mapper.Map<GetMotorcycleMetadataTypeValuesByIdResponse>(motorcycleMetadataTypeValue);
        var response = new Response<GetMotorcycleMetadataTypeValuesByIdResponse>(result);
        return Task.FromResult(response);
    }
}