using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Cities.GetAll;

public class GetAllCitiesRequest(Guid? brandId = null, Guid? brandModelId = null) : IRequest<Response<List<GetAllCitiesResponse>>>
{
    public Guid? BrandId { get; } = brandId;
    public Guid? BrandModelId { get; } = brandModelId;
}