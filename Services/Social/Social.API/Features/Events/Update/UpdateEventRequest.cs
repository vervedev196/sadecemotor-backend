using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Events.Update;

public class UpdateEventRequest(string roleName) : IRequest
{
    public Guid EventId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Location { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public string? ImageUrl { get; set; }
    public string? CroppedImageUrl { get; set; } 

    [JsonConverter(typeof(StringEnumConverter))]
    public EventType Type { get; set; }

    public List<Guid>? Communities { get; set; }
    [JsonIgnore] public Guid AccountId { get; set; }
    
    [JsonIgnore] public string? ModifiedBy { get; set; }
    
    [JsonIgnore] public string? Role { get; set; } = roleName;
}