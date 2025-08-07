using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Brands.Update;

public class UpdateBrandRequest : LoggableRequest, IRequest
{
    internal Guid BrandId { get; set; } 
    public string Name { get; set; }
    public string Slug { get; set; }
    public IFormFile? Image { get; set; }
    internal string ModifiedBy { get; set; }
    public int? FeaturedOrder { get; set; }
    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}