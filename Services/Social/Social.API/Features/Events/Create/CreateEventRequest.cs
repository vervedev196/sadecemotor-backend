using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Events.Create;

public class CreateEventRequest : IRequest<Response<CreateEventResponse>>
{
    public string Title { get; set; }
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Location { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public string? ImageUrl { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public EventType Type { get; set; }

    public List<Guid>? Communities { get; set; }
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public string? CreatedBy { get; set; }
}