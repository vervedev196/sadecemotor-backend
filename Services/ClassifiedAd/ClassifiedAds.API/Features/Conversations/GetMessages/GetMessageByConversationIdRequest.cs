using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Conversations.GetMessages;

public class GetMessageByConversationIdRequest(Guid accountId, Guid conversationId, int pageIndex = 1, int pageSize = 10)
    : IRequest<PagedResponse<GetMessageByConversationIdResponse>>
{
    [JsonIgnore] public Guid AccountId { get; } = accountId;
    public Guid ConversationId { get; } = conversationId;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}