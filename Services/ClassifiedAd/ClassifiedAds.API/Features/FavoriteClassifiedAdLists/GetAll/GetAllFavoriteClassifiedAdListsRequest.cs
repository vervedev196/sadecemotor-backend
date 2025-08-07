using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.GetAll;

public class GetAllFavoriteClassifiedAdListsRequest() : IRequest<Response<List<GetAllFavoriteClassifiedAdListsResponse>>>
{
     internal Guid AccountId { get; set; }
}