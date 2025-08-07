using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAdLists;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Update;

public class UpdateFavoriteClassifiedAdListRequestHandler(IFavoriteClassifiedAdGroupRepository favoriteClassifiedAdGroupRepository, IMapper mapper)
    : IRequestHandler<UpdateFavoriteClassifiedAdListRequest>
{
    public async Task Handle(UpdateFavoriteClassifiedAdListRequest request,
        CancellationToken cancellationToken)
    {
        var listSpecification = new GetFavoriteClassifiedAdListByNameSpecification(request.AccountId, request.ListId);
        var list = favoriteClassifiedAdGroupRepository.Get(listSpecification);
        
        if (list == null)
            throw new FavoriteClassifiedAdGroupNotFoundException(ErrorMessages.FavoriteClassifiedAdListNotFound);

        list.Update(request.Name, request.SmsNotification, request.EmailNotification, request.ModifiedBy);
        favoriteClassifiedAdGroupRepository.Update(list);
        await favoriteClassifiedAdGroupRepository.SaveAsync(cancellationToken);
    }
}