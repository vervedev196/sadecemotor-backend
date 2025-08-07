using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.VehicleTypes.GetAll;

public class GetAllRequest(bool getActive = false) : IRequest<Response<List<GetAllResponse>>>
{
    public bool GetActives { get; set; } = getActive;
}