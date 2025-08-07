using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Create;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAdLists;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.Create;

public class CreateFavoriteClassifiedAdRequestHandler(
    IFavoriteClassifiedAdRepository favoriteClassifiedAdRepository,
    IFavoriteClassifiedAdGroupRepository favoriteClassifiedAdGroupRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IBus bus,
    IMapper mapper)
    : IRequestHandler<CreateFavoriteClassifiedAdRequest,
        SadeceMotor.Shared.Models.Response<CreateFavoriteClassifiedAdResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<CreateFavoriteClassifiedAdResponse>> Handle(
        CreateFavoriteClassifiedAdRequest request,
        CancellationToken cancellationToken)
    {
        var favoriteClassifiedAdGroupSpecification =
            new GetFavoriteClassifiedAdListByIdSpecification(request.FavoriteClassifiedAdListId);
        var favoriteClassifiedAdGroup = favoriteClassifiedAdGroupRepository.Get(favoriteClassifiedAdGroupSpecification);

        if (favoriteClassifiedAdGroup == null || favoriteClassifiedAdGroup.AccountId != request.AccountId)
        {
            throw new FavoriteClassifiedAdGroupNotFoundException(ErrorMessages.FavoriteClassifiedAdListNotFound);
        }

        var favoriteClassifiedAdSpecification =
            new GetFavoriteClassifiedAdInListByClassifiedAdIdSpecification(request.FavoriteClassifiedAdListId,
                request.ClassifiedAdId);
        var favoriteClassifiedAd = favoriteClassifiedAdRepository.Get(favoriteClassifiedAdSpecification);

        if (favoriteClassifiedAd != null)
            throw new FavoriteClassifiedAdAlreadyExistException(ErrorMessages.FavoriteClassifiedAdAlreadyExist);

        var favoriteGroupModel =
            new FavoriteClassifiedAd(request.FavoriteClassifiedAdListId, request.ClassifiedAdId, request.CreatedBy);
        favoriteClassifiedAdRepository.Add(favoriteGroupModel);
        await favoriteClassifiedAdRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateFavoriteClassifiedAdResponse>(favoriteGroupModel);
        var response = new SadeceMotor.Shared.Models.Response<CreateFavoriteClassifiedAdResponse>(result);

        var favoriteCountSpecification =
            new GetAllFavoriteClassifiedAdByClassifiedAdIdSpecification(request.ClassifiedAdId);
        var count = favoriteClassifiedAdRepository.Count(favoriteCountSpecification);

        if (count % 5 == 0)
        {
            var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.ClassifiedAdId);
            var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);
             await bus.Publish(new ClassifiedAdFavoriteCountEvent(NotificationType.ClassifiedAdFavoriteCount,
                request.ClassifiedAdId, classifiedAd.CustomerId, count), cancellationToken);
        }

        return response;
    }
}