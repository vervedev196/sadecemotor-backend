using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Posts.Complain;

public class PostComplainResponse
{
    public Guid Id { get; set; }
    public Guid PostId { get; set; }
    public string Reason { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ComplainStatusType Status { get; set; }
}