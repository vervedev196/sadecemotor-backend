using MediatR;
using Newtonsoft.Json;

namespace ClassifiedAds.API.Features.Conversations.DeleteForOneAccount;

public class DeleteForOneAccountRequest(Guid accountId, Guid conversationId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid ConversationId { get; } = conversationId;
}