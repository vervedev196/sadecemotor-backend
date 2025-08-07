using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Conversations.SendMessage;

public class SendMessageRequest : IRequest<Response<SendMessageResponse>>
{
    [JsonIgnore] public Guid ConversationId { get; set; }
    [JsonIgnore] public Guid SenderId { get; set; }
    public string Message { get; set; }
}