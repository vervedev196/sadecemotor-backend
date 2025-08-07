using ClassifiedAds.Data.ElasticSearch.Abstractions;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class ClassifiedAdMedia : BaseEntity<Guid>
{
    [Boolean(Name = "is_Cover")] public bool IsCover { get; set; }

    [Number(NumberType.Integer, Name = "order")]
    public int Order { get; set; }

    [PropertyName("url")] public string? Url { get; set; }

    [Number(NumberType.Integer, Name = "type")]
    public ElasticClassifiedAdMediaType Type { get; set; }
}