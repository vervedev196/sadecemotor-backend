using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAdLists;
using MediatR;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Delete;

public class DeleteFavoriteClassifiedAdListRequestHandler(IFavoriteClassifiedAdGroupRepository favoriteClassifiedAdGroupRepository) : IRequestHandler<DeleteFavoriteClassifiedAdListRequest>
{
    public async Task Handle(DeleteFavoriteClassifiedAdListRequest request, CancellationToken cancellationToken)
    {
        var favoriteClassifiedAdGroupSpecification = new GetFavoriteClassifiedAdListByIdSpecification(request.Id);
        var favoriteClassifiedAdGroup = favoriteClassifiedAdGroupRepository.Get(favoriteClassifiedAdGroupSpecification);

        if (favoriteClassifiedAdGroup == null || favoriteClassifiedAdGroup.AccountId != request.AccountId)
        {
            throw new FavoriteClassifiedAdGroupNotFoundException(ErrorMessages.FavoriteClassifiedAdListNotFound);
        }

        favoriteClassifiedAdGroupRepository.Remove(favoriteClassifiedAdGroup);
        await favoriteClassifiedAdGroupRepository.SaveAsync(cancellationToken);
    }
}