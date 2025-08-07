using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.VehicleTypes;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.VehicleTypes.Update;

public class UpdateVehicleTypeRequestHandler(IVehicleTypeRepository vehicleTypeRepository, IStorage storage) : IRequestHandler<UpdateVehicleTypeRequest, Response<UpdateVehicleTypeResponse>>
{
    public async Task<Response<UpdateVehicleTypeResponse>> Handle(UpdateVehicleTypeRequest request, CancellationToken cancellationToken)
    {
        var checkNameSpecification = new GetVehicleTypeByIdSpecification(request.VehicleTypeId);
        var vehicleType = vehicleTypeRepository.Get(checkNameSpecification);
        if (vehicleType == null)
        {
            throw new VehicleTypeNotFoundException(ErrorMessages.VehicleTypeNotFound);
        }
        
        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync("classifieds-service/vehicle", request.Name.GenerateSlug(),
                request.Image)
            : vehicleType.ImageUrl;
        
        vehicleType.Update(request.Name, imageUrl);
        
        vehicleTypeRepository.Update(vehicleType);
        await vehicleTypeRepository.SaveAsync(cancellationToken);
        
        return new Response<UpdateVehicleTypeResponse>(new UpdateVehicleTypeResponse
        {
            VehicleTypeId = vehicleType.VehicleTypeId
        });
    }
}