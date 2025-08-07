using MediatR;
using Newtonsoft.Json;

namespace ClassifiedAds.API.Features.Conversations.Complain;

public class ConversationComplainRequest : IRequest
{
    [JsonIgnore] public Guid ComplainerId { get; set; }
    [JsonIgnore] public Guid ConversationId { get; set; }
    public string Reason { get; set; }
}