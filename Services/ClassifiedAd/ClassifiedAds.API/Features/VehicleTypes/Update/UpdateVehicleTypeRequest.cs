using AutoMapper;
using ClassifiedAds.API.Features.VehicleTypes.Create;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.VehicleTypes.Update;

public class UpdateVehicleTypeRequest : IRequest<Response<UpdateVehicleTypeResponse>>
{
    internal Guid VehicleTypeId { get; set; }
    public string Name { get; set; }
    public IFormFile? Image { get; set; }
}