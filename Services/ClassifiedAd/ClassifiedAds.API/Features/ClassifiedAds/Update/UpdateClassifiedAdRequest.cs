using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.ClassifiedAds.Update;

public class UpdateClassifiedAdRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid Id { get; set; }
    public Guid BrandId { get; set; }
    public Guid? ModelId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid CityId { get; set; }
    public Guid TownId { get; set; }
    public List<UpdateDynamicFormDetail> Details { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public Money Price { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public CommunicationPreferenceType CommunicationPreference { get; set; }

    [JsonIgnore] public Guid CustomerId { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}

public class UpdateDynamicFormDetail
{
    public Guid TypeId { get; set; }
    public string Value { get; set; }
}