using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAdLists;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Get;

public class GetFavoriteClassifiedAdListsRequestHandler(
    IFavoriteClassifiedAdGroupRepository favoriteClassifiedAdGroupRepository,
    IMapper mapper)
    : IRequestHandler<GetFavoriteClassifiedAdListsRequest, Response<GetFavoriteClassifiedAdListsResponse>>
{
    public Task<Response<GetFavoriteClassifiedAdListsResponse>> Handle(
        GetFavoriteClassifiedAdListsRequest request, CancellationToken cancellationToken)
    {
        var favoriteClassifiedAdListsSpecificationSpecification =
            new GetFavoriteClassifiedAdListByIdSpecification(request.AccountId, request.ListId, "FavoriteClassifiedAds",
                "FavoriteClassifiedAds.ClassifiedAd", "FavoriteClassifiedAds.ClassifiedAd.Media");
        var favoriteClassifiedAdLists =
            favoriteClassifiedAdGroupRepository.Get(favoriteClassifiedAdListsSpecificationSpecification);

        var result = mapper.Map<GetFavoriteClassifiedAdListsResponse>(favoriteClassifiedAdLists);
        var response = new Response<GetFavoriteClassifiedAdListsResponse>(result);

        return Task.FromResult(response);
    }
}