using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.Update;

public class UpdateClassifiedAdMediaRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid ClassifiedAdMediaId { get; set; }
    [JsonIgnore] public Guid ClassifiedAdId { get; set; }
    public bool IsCover { get; set; }
    public int Order { get; set; }
    public int? RotateAngle { get; set; }
    public ClassifiedAdMediaType MediaType { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}