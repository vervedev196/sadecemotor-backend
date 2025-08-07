using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.VehicleTypes;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.VehicleTypes.Create;

public class CreateVehicleTypeRequestHandler(IVehicleTypeRepository vehicleTypeRepository, IStorage storage)
    : IRequestHandler<CreateVehicleTypeRequest, Response<CreateVehicleTypeResponse>>
{
    public async Task<Response<CreateVehicleTypeResponse>> Handle(CreateVehicleTypeRequest request, CancellationToken cancellationToken)
    {
        var checkNameSpecification = new GetVehicleTypeByNameSpecification(request.Name);
        var vehicleTypeCheck = vehicleTypeRepository.Any(checkNameSpecification);
        if (vehicleTypeCheck)
        {
            throw new VehicleTypeAlreadyExistException(ErrorMessages.VehicleTypeAlreadyExist);
        }
        
        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync("classifieds-service/vehicle", request.Name.GenerateSlug(),
                request.Image)
            : "";
        var vehicleType = new VehicleType(request.Name, imageUrl);

        vehicleTypeRepository.Add(vehicleType);
        await vehicleTypeRepository.SaveAsync(cancellationToken);
        
        return new Response<CreateVehicleTypeResponse>(new CreateVehicleTypeResponse
        {
            VehicleTypeId = vehicleType.VehicleTypeId
        });
    }
}