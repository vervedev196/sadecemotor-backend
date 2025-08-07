using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAdLists;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Create;

public class CreateFavoriteClassifiedAdListRequestHandler(IFavoriteClassifiedAdGroupRepository favoriteClassifiedAdGroupRepository, IMapper mapper)
    : IRequestHandler<CreateFavoriteClassifiedAdListRequest, Response<CreateFavoriteClassifiedAdListResponse>>
{
    public async Task<Response<CreateFavoriteClassifiedAdListResponse>> Handle(CreateFavoriteClassifiedAdListRequest request,
        CancellationToken cancellationToken)
    {
        var groupSpecification = new GetFavoriteClassifiedAdListByNameSpecification(request.AccountId, request.Name);
        var group = favoriteClassifiedAdGroupRepository.Get(groupSpecification);
        
        if (group != null)
            throw new FavoriteGroupAlreadyExistException(ErrorMessages.FavoriteListAlreadyExist);

        var favoriteGroupModel =
            new FavoriteClassifiedAdList(request.AccountId, request.Name, request.SmsNotification, request.EmailNotification, request.CreatedBy);
        favoriteClassifiedAdGroupRepository.Add(favoriteGroupModel);
        await favoriteClassifiedAdGroupRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateFavoriteClassifiedAdListResponse>(favoriteGroupModel);
        var response = new Response<CreateFavoriteClassifiedAdListResponse>(result);

        return response;
    }
}