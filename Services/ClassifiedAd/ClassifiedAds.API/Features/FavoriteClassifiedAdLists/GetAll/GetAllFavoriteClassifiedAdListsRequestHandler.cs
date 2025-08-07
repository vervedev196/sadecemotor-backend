using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAdLists;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.GetAll;

public class GetAllFavoriteClassifiedAdListsRequestHandler(
    IFavoriteClassifiedAdGroupRepository favoriteClassifiedAdGroupRepository,
    IMapper mapper)
    : IRequestHandler<GetAllFavoriteClassifiedAdListsRequest, Response<List<GetAllFavoriteClassifiedAdListsResponse>>>
{
    public Task<Response<List<GetAllFavoriteClassifiedAdListsResponse>>> Handle(
        GetAllFavoriteClassifiedAdListsRequest request, CancellationToken cancellationToken)
    {
        var favoriteClassifiedAdListsSpecificationSpecification =
            new GetAllFavoriteClassifiedAdListsSpecification(request.AccountId, "FavoriteClassifiedAds",
                "FavoriteClassifiedAds.ClassifiedAd", "FavoriteClassifiedAds.ClassifiedAd.Media");
        var favoriteClassifiedAdLists =
            favoriteClassifiedAdGroupRepository.GetAll(favoriteClassifiedAdListsSpecificationSpecification);
;

        var result = mapper.Map<List<GetAllFavoriteClassifiedAdListsResponse>>(favoriteClassifiedAdLists);
        var response = new Response<List<GetAllFavoriteClassifiedAdListsResponse>>(result);

        return Task.FromResult(response);
    }
}