using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.GetById;

public class GetEventByIdResponse
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string OwnerProfilePicture { get; set; }
    public string Owner { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ElasticEventType Type { get; set; }

    public string? ImageUrl { get; set; }
    public string? CroppedImageUrl { get; set; }
    public string? Location { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool Joined { get; set; }
    [JsonIgnore] public List<AccountEvent>? AccountEvents { get; set; }

    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}