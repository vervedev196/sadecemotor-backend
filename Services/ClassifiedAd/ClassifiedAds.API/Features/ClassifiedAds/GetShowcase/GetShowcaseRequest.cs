using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetShowcase;

public class GetShowcaseRequest(Guid? vehicleTypeId) : IRequest<Response<List<GetShowcaseResponse>>>, ICacheableRequest
{
    public Guid? VehicleTypeId { get; } = vehicleTypeId;
    public bool Bypassed { get; } = false;
    public string Key { get; } = $"GetShowcaseRequest:{vehicleTypeId ?? Guid.Empty}";
    public TimeSpan? Expiration { get; set; }
    public TimeSpan? AbsoluteExpirationRelativeToNow { get; } = TimeSpan.FromMinutes(3);
}