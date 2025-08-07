using ClassifiedAds.Data.ElasticSearch.Abstractions;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class Metadata : BaseEntity<Guid>
{
    [Number(NumberType.Integer, Name = "form_type")]
    public ElasticMetadataFormType FormType { get; set; }

    [Number(NumberType.Integer, Name = "constant_type")]
    public ElasticMetadataConstantType? MetadataConstantType { get; set; }

    [Number(NumberType.Integer, Name = "order")]
    public int? Order { get; set; }

    [Keyword(Name = "metadata_type_id")] public Guid? MetadataTypeId { get; set; }
    [PropertyName("metadata_type")] public string? MetadataType { get; set; }
    [Keyword(Name = "metadata_value_id")] public Guid? MetadataValueId { get; set; }
    [PropertyName("metadata_value")] public string? MetadataValue { get; set; }

    [Number(NumberType.Integer, Name = "metadata_numeric_value")]
    public int? MetadataNumericValue { get; set; }

    [PropertyName("text")] public string? Text { get; set; }
    [PropertyName("suffix")] public string? Suffix { get; set; }
    [PropertyName("config")] public MetadataConfig? Config { get; set; }
    [Keyword(Name = "type-slug")] public string TypeSlug { get; set; }
    [Keyword(Name = "value-slug")] public string ValueSlug { get; set; }
}