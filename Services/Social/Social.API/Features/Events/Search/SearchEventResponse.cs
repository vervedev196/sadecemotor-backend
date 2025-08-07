using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.API.Features.Events.SearchEvents;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.Search;

public class SearchEventResponse
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ElasticEventType Type { get; set; }
    public SearchEventsResponseOwner? Owner { get; set; }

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