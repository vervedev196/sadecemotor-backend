using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.AddActive;

public class AddActiveClassifiedAdAcceleratePackageRequest : IRequest
{
    [JsonIgnore] public Guid ClassifiedAdId { get; set; }
    public List<AcceleratePlace> AcceleratePlace { get; set; }
    public ClassifiedAdAcceleratePackagePeriod Period { get; set; }
    [JsonIgnore] public string CreatedBy { get; set; }
}