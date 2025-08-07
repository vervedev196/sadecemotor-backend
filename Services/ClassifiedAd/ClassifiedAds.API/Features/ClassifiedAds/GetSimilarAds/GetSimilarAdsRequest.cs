using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetSimilarAds;

public class GetSimilarAdsRequest()
    : IRequest<Response<List<GetSimilarAdsResponse>>>
{
    public Guid ClassifiedAdId { get; set; }
    public Guid? BrandId { get; set; }
    public Guid? BrandModeId { get; set; }
    public Guid? VehicleTypeId { get; set; }
}