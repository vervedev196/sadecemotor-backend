using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.Create;

public class CreateClassifiedAdRequest : LoggableRequest, IRequest<Response<CreateClassifiedAdResponse>>
{
    public Guid BrandId { get; set; }
    public Guid? ModelId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid CityId { get; set; }
    public Guid TownId { get; set; }
    public List<DynamicFormDetail> Details { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public string? NewBrandName { get; set; }
    public Money Price { get; set; }
 
    [JsonConverter(typeof(StringEnumConverter))]
    public CommunicationPreferenceType CommunicationPreference { get; set; }
    [JsonIgnore] public Guid CustomerId { get; set; }
    [JsonIgnore] public string CreatedBy { get; set; }
    public string? Device { get; set; }
}

public class DynamicFormDetail
{
    public Guid TypeId { get; set; }
    public string Value { get; set; }
}