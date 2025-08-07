using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandModels.Update;

public class UpdateBrandModelRequest : LoggableRequest, IRequest
{
    internal Guid BranModelId { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public IFormFile? Image { get; set; }
    internal string ModifiedBy { get; set; }
    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}