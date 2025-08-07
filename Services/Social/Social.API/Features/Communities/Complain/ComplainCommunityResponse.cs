using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.Complain;

public class ComplainCommunityResponse
{
    public Guid Id { get; set; }
    public Guid CommunityId { get; set; }
    public Guid PostId { get; set; }
    public string Reason { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ComplainStatusType Status { get; set; }
}