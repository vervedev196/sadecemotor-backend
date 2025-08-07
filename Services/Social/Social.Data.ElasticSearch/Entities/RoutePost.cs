using Nest;
using Social.Data.ElasticSearch.Abstractions;

namespace Social.Data.ElasticSearch.Entities;

public class RoutePost : BaseEntity<Guid>
{
    [Keyword(Name = "distance")] public string? Distance { get; set; }
    [Keyword(Name = "from")] public string? From { get; set; }
    [Keyword(Name = "to")] public string? To { get; set; }
    [Date(Name = "date")] public DateTime Date { get; set; }
}