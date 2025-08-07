using MediatR;
using Newtonsoft.Json;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.Update;

public class UpdateAcceleratePackagePriceRequest : IRequest
{
    [JsonIgnore] internal Guid AcceleratePackagePriceId { get; set; }
    public decimal MonthlyPrice { get; protected set; }
    public decimal WeeklyPrice { get; protected set; }
    [JsonIgnore] internal string ModifiedBy { get; set; }
}