using Nest;
using Social.Data.ElasticSearch.Abstractions;

namespace Social.Data.ElasticSearch.Entities;

public class PostMedia : BaseEntity<Guid>
{
    [Keyword(Name = "url")] public string Url { get; set; }
}