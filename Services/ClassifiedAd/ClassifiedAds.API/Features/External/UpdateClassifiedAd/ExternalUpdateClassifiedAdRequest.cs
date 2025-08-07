using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.External.UpdateClassifiedAd;

public class ExternalUpdateClassifiedAdRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public decimal? Amount { get; set; }
    public ClassifiedAdStatusType? Status { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}