using Nest;
using Social.Data.ElasticSearch.Abstractions;

namespace Social.Data.ElasticSearch.Entities;

public class PostCommunity : BaseEntity<Guid>
{
    [PropertyName("name")] public string Name { get; set; }
}