using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Get;

public class GetFavoriteClassifiedAdListsRequest(Guid accountId, Guid listId) : IRequest<Response<GetFavoriteClassifiedAdListsResponse>>
{
     internal Guid AccountId { get; } = accountId;
     public Guid ListId { get; } = listId;
}