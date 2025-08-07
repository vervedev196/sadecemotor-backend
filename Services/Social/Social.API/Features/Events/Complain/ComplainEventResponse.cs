using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Events.Complain;

public class ComplainEventResponse
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public string Reason { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ComplainStatusType Status { get; set; }
}