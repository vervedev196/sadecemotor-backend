using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.GetPopularEvents;

public class GetPopularEventsResponse
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ElasticEventType Type { get; set; }
    public GetPopulerEventsResponseOwner? Owner { get; set; }
    
    [JsonIgnore] public List<AccountEvent>? AccountEvents { get; set; }
    public List<GetPopularEventsResponseJoinedMembers>? JoinedMembers { get; set; }
    public int TotalMembers { get; set; }

    public bool Joined { get; set; }
    public string? ImageUrl { get; set; }
    public string? Location { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class GetPopularEventsResponseJoinedMembers
{
    public Guid AccountId { get; set; }
    public string AccountFullName { get; set; }
    public string? UserName { get; set; }
    public string? ProfilePictureUrl { get; set; }
}

public class GetPopulerEventsResponseOwner
{
    public Guid AccountId { get; set; }
    public string AccountFullName { get; set; }
    public string? UserName { get; set; }
    public string? ProfilePictureUrl { get; set; }
}