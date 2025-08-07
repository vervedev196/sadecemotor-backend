using MediatR;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Delete;

public class DeleteFavoriteClassifiedAdListRequest(Guid favoriteGroupId) : IRequest
{
    public Guid Id { get; } = favoriteGroupId;
    internal Guid AccountId { get; set; }
}