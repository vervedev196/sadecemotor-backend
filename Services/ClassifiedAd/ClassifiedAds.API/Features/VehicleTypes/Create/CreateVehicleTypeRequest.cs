using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.VehicleTypes.Create;

public class CreateVehicleTypeRequest : IRequest<Response<CreateVehicleTypeResponse>>
{
    public string Name { get; set; }
    public IFormFile? Image { get; set; }
}