using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Communities.SearchCommunity;

public class SearchCommunityRequestHandler(IElasticCommunityRepository elasticCommunityRepository, IMapper mapper)
    : IRequestHandler<SearchCommunityRequest, PagedResponse<SearchCommunityResponse>>
{
    public async Task<PagedResponse<SearchCommunityResponse>> Handle(SearchCommunityRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var communitiesResponse = await elasticCommunityRepository.Search(request.Keyword, request.CommunityListType, pageIndex, request.PageSize, cancellationToken);
        var count = (int)communitiesResponse.Total;

        var communities = communitiesResponse.Hits.Select(hit => hit.Source);

        var result = mapper.Map<List<SearchCommunityResponse>>(communities);

        foreach (var data in result)
        {
            var community = communities.FirstOrDefault(p => p.Id == data.Id);
            if (community == null)
            {
                continue;
            }
            data.Avatars = community.AccountCommunity.Where(account => account.AcceptanceStatus == ElasticCommunityAcceptanceType.Accepted && !string.IsNullOrWhiteSpace(account.ProfilePictureUrl))
                .Select(account => account.ProfilePictureUrl.ToAbsoluteUrl())
                .ToList();
            data.Joined = community.AccountCommunity.Exists(p => p.AccountId == request.AccountId);
            data.MembersCount = community.AccountCommunity.Count(p => p.AcceptanceStatus == ElasticCommunityAcceptanceType.Accepted);
        }


        var response = new PagedResponse<SearchCommunityResponse>(result, count, request.PageIndex, request.PageSize);

        return response;
    }
}