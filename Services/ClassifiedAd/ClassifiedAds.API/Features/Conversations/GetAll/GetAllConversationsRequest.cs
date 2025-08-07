using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Conversations.GetAll;

public class GetAllConversationsRequest(Guid accountId) : IRequest<Response<List<GetAllConversationsResponse>>>
{
    public Guid AccountId { get; } = accountId;
}