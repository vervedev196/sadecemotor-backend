using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Abstractions;

public abstract class BaseEntity<TKey>
{
    [Keyword(Name = "id")] public TKey Id { get; set; }
}