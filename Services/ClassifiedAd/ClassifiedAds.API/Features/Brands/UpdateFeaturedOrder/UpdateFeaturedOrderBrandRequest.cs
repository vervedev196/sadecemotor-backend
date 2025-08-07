using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.Brands.UpdateFeaturedOrder;

public class UpdateFeaturedOrderBrandRequest : LoggableRequest, IRequest
{
    internal Guid BrandId { get; set; } 
    public int? FeaturedOrder { get; set; }
    internal string ModifiedBy { get; set; }
}