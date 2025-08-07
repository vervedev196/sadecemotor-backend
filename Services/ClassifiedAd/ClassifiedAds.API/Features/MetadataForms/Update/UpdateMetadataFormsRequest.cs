using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.ValueObjects;
using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ClassifiedAds.API.Features.MetadataForms.Update;

public class UpdateMetadataFormsRequest : IRequest
{
    [JsonIgnore] public Guid MetadataFormId { get; set; }

    [JsonProperty("form_type"), JsonConverter(typeof(StringEnumConverter))]
    public MetadataFormType FormType { get; set; }

    [JsonProperty("control_type"), JsonConverter(typeof(StringEnumConverter))]
    public ControlType ControlType { get; set; }

    public int Order { get; set; }
    public string Label { get; set; }
    public string? Mask { get; set; }

    [JsonProperty("mask_type"), JsonConverter(typeof(StringEnumConverter))]
    public MaskType MaskType { get; set; }

    public string Placeholder { get; set; }
    public bool MultipleSelection { get; set; }
    public bool Required { get; set; }
    public bool Filterable { get; set; }
    public List<MetadataFormValidation>? ValidationRules { get; set; }
}