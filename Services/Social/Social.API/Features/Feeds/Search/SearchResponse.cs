using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Feeds.Search;

public class SearchResponse
{
    public int TotalPosts { get; set; }
    public int TotalEvents { get; set; }
    public int TotalCommunities { get; set; }
    public List<SearchResponsePost> Posts { get; set; }
    public List<SearchResponseEvent> Events { get; set; }
    public List<SearchResponseCommunity> Communities { get; set; }
}

public class SearchResponsePost
{
    public Guid Id { get; set; }
    public string Content { get; set; }
}

public class SearchResponseEvent
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ElasticEventType Type { get; set; }

    public string? ImageUrl { get; set; }
    public string? Location { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool Joined { get; set; }
    public int MembersCount { get; set; }
    public List<string?> Avatars { get; set; }
    [JsonIgnore] public List<AccountEvent>? AccountEvents { get; set; }

    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SearchResponseCommunity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}