using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAdLists;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;
using MediatR;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.Delete;

public class DeleteFavoriteClassifiedAdRequestHandler(IFavoriteClassifiedAdRepository favoriteClassifiedAdRepository) : IRequestHandler<DeleteFavoriteClassifiedAdRequest>
{
    public async Task Handle(DeleteFavoriteClassifiedAdRequest request, CancellationToken cancellationToken)
    {
        var favoriteClassifiedAdSpecification = new GetFavoriteClassifiedAdByIdSpecification(request.AccountId, request.ClassifiedAdId);
        var favoriteClassifiedAd = favoriteClassifiedAdRepository.GetAll(favoriteClassifiedAdSpecification).ToList();

        if (favoriteClassifiedAd == null || favoriteClassifiedAd.Count == 0)
        {
            throw new FavoriteClassifiedAdNotFoundException(ErrorMessages.FavoriteClassifiedAdNotFound);
        }

        favoriteClassifiedAdRepository.RemoveRange(favoriteClassifiedAd);
        await favoriteClassifiedAdRepository.SaveAsync(cancellationToken);
    }
}