using Nest;
using Social.Data.ElasticSearch.Abstractions;

namespace Social.Data.ElasticSearch.Entities;

public class ClassifiedAdPost : BaseEntity<Guid>
{
    [Keyword(Name = "listing_id")]
    public Guid ListingId { get; set; }
    
    [Number(NumberType.Integer, Name = "number")]
    public int? Number { get; set; }

    [PropertyName("title")] public string? Title { get; set; }

    [Number(NumberType.Double, Name = "price")]
    public decimal? Price { get; set; }

    [Keyword(Name = "slug")] public string? Slug { get; set; }
    [Keyword(Name = "url")] public string? Url { get; set; }
    [Keyword(Name = "currency")] public string? Currency { get; set; }
    [Text(Name = "images")] public List<string> Images { get; set; }
    [Text(Name = "tags")] public List<string> Tags { get; set; }
}