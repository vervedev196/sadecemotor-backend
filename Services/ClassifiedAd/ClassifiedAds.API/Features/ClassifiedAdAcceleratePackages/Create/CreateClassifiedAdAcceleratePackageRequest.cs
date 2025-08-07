using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Create;

public class CreateClassifiedAdAcceleratePackageRequest : IRequest<Response<CreateClassifiedAdAcceleratePackageResponse>>
{
    [JsonIgnore] public Guid ClassifiedAdId { get; set; }
    public Guid AcceleratePackagePriceId { get; set; }
    public ClassifiedAdAcceleratePackagePeriod Period { get; set; }
    [JsonIgnore] public string CreatedBy { get; set; }
}