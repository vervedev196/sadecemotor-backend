using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.External.CreateClassifiedAd;

public class ExternalCreateClassifiedAdRequest : LoggableRequest, IRequest<Response<ExternalCreateClassifiedAdResponse>>
{
    public Guid BrandId { get; set; }
    public Guid? ModelId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid CityId { get; set; }
    public Guid TownId { get; set; }
    public List<ExternalClassifiedAdCreateDynamicFormDetail> Details { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public CommunicationPreferenceType CommunicationPreference { get; set; }
    public string AccountEmail { get; set; }
    public ClassifiedAdStatusType Status { get; set; }
    [JsonIgnore] public string CreatedBy { get; set; }
}

public class ExternalClassifiedAdCreateDynamicFormDetail
{
    public Guid TypeId { get; set; }
    public string Value { get; set; }
}