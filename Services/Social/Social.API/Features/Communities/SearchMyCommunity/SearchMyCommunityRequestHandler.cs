using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Communities.SearchMyCommunity;

public class SearchMyCommunityRequestHandler(IElasticCommunityRepository elasticCommunityRepository,IMapper mapper) : IRequestHandler<SearchMyCommunityRequest, PagedResponse<SearchMyCommunityResponse>>
{
    public async Task<PagedResponse<SearchMyCommunityResponse>> Handle(SearchMyCommunityRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var communitiesResponse = await elasticCommunityRepository.SearchByAccount(request.AccountId, request.Keyword, pageIndex, request.PageSize, cancellationToken);
        var count = (int)communitiesResponse.Total;

        var communities = communitiesResponse.Hits.Select(hit => hit.Source);
        var result = mapper.Map<List<SearchMyCommunityResponse>>(communities);
        foreach (var data in result)
        {
            data.IsOwner = communities.Any(p => p.OwnerId == request.AccountId);
        }
        var response = new PagedResponse<SearchMyCommunityResponse>(result, count, request.PageIndex, request.PageSize);
        
        return response;
    }
}