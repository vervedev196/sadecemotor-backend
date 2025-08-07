using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.GetAll;

public class GetFavoriteClassifiedAdsByListIdRequest(Guid accountId, Guid listId) : IRequest<Response<List<GetFavoriteClassifiedAdsByListIdResponse>>>
{
     internal Guid AccountId { get; } = accountId;
     public Guid ListId { get; } = listId;
}