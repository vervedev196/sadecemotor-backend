using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ClassifiedAds.API.Features.MetadataForms.GetByCategoryId;

public class GetMetadataFormsByCategoryIdResponse
{
    public Guid Id { get; set; }
    public Guid MetadataTypeId { get; set; }

    [JsonProperty("control_type"), JsonConverter(typeof(StringEnumConverter))]
    public ControlType ControlType { get; set; }

    [JsonProperty("form_type"), JsonConverter(typeof(StringEnumConverter))]
    public MetadataFormType FormType { get; set; }

    public int Order { get; set; }
    public string Label { get; set; }
    public string Placeholder { get; set; }
    public bool MultipleSelection { get; set; }
    public bool Required { get; set; }
    public bool Filterable { get; set; }
    public string? Mask { get; set; }
    public string? Suffix { get; set; }
    
    [JsonProperty("mask_type"), JsonConverter(typeof(StringEnumConverter))]
    public MaskType MaskType { get; set; }
    
    public List<MetadataFormValidation> ValidationRules { get; set; }
    public List<MetadataFormOption>? Options { get; set; }
}