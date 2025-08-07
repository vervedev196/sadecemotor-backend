using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Brands.Create;

public class CreateBrandRequest : LoggableRequest, IRequest<Response<CreateBrandResponse>>
{
    public string Name { get; set; }
    public string Slug { get; set; }
    public IFormFile? Image { get; set; }
    public Guid CategoryId { get; set; }
    public int? FeaturedOrder { get; set; }
    internal string CreatedBy { get; set; }
    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}