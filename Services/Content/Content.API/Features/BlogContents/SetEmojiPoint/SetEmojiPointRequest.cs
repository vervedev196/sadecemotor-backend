using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.BlogContents.SetEmojiPoint;

public class SetEmojiPointRequest : IRequest
{
    [JsonIgnore]
    public Guid BlogContentId { get; set; }
    [JsonIgnore]
    public Guid AccountId { get; set; }
    public ContentReactionType ReactionType { get; set; }
}