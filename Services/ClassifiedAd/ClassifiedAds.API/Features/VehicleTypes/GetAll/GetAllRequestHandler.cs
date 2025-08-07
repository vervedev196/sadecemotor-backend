using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.VehicleTypes;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.VehicleTypes.GetAll;

public class GetAllRequestHandler(IVehicleTypeRepository vehicleTypeRepository, IClassifiedAdRepository classifiedAdRepository, IMapper mapper) : IRequestHandler<GetAllRequest, Response<List<GetAllResponse>>>
{
    public async Task<Response<List<GetAllResponse>>> Handle(GetAllRequest request, CancellationToken cancellationToken)
    {
        List<VehicleType> vehicleTypes = [];
        if (request.GetActives)
        {
            var getClassifiedAdVehicleIds = await classifiedAdRepository.GetActiveClassifiedAdVehicleTypes();
            var vehicleTypeSpecification = new GetVehicleTypeByIdSpecification(getClassifiedAdVehicleIds);
            vehicleTypes = vehicleTypeRepository.GetAll(vehicleTypeSpecification).ToList();
        }
        else
        {
            var vehicleTypeSpecification = new GetAllVehicleSpecification();
            vehicleTypes = vehicleTypeRepository.GetAll(vehicleTypeSpecification).ToList();
        }
        

        var result = mapper.Map<List<GetAllResponse>>(vehicleTypes);
        var response = new Response<List<GetAllResponse>>(result);

        return response;
    }
}