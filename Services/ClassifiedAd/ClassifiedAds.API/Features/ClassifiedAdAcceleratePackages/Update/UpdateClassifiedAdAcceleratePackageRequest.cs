using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Update;

public class UpdateClassifiedAdAcceleratePackageRequest : IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid ClassifiedAdId { get; set; }
    public List<AcceleratePlace> AcceleratePlace { get; set; }
    public ClassifiedAdAcceleratePackagePeriod Period { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}