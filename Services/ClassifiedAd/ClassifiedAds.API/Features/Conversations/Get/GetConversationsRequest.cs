using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Conversations.Get;

public class GetConversationRequest(Guid conversationId, Guid accountId) : IRequest<Response<GetConversationResponse>>
{
    public Guid ConversationId { get; } = conversationId;
    public Guid AccountId { get; } = accountId;
}