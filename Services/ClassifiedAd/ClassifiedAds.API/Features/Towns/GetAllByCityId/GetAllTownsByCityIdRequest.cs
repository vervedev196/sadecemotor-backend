using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Towns.GetAllByCityId;

public class GetAllTownsByCityIdRequest(Guid cityId) : IRequest<Response<List<GetAllTownsByCityIdResponse>>>
{
    public Guid CityId { get; } = cityId;
}