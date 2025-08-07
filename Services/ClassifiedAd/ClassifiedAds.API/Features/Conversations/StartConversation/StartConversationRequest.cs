using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Conversations.StartConversation;

public class StartConversationRequest : IRequest<Response<StartConversationResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    public Guid ClassifiedAdId { get; set; }
}