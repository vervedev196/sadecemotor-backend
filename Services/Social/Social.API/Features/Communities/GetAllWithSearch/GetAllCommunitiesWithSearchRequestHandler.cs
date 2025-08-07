using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Communities.GetAllWithSearch;

public class GetAllCommunitiesWithSearchRequestHandler(IElasticCommunityRepository elasticCommunityRepository, IMapper mapper)
    : IRequestHandler<GetAllCommunitiesWithSearchRequest, PagedResponse<GetAllCommunitiesWithSearchResponse>>
{
    public async Task<PagedResponse<GetAllCommunitiesWithSearchResponse>> Handle(GetAllCommunitiesWithSearchRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        List<Community> communities;
        int count = 0;
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var communitiesResponse = await elasticCommunityRepository.Search(request.Keyword, pageIndex, request.PageSize, cancellationToken);
            communities = communitiesResponse.Hits.Select(hit => hit.Source).Where(c=>c.CloseReason == null).ToList();
            count = (int)communitiesResponse.Total;
        }
        else
        {
            var communitiesResponse = await elasticCommunityRepository.GetAll(request.CommunityListType, pageIndex, request.PageSize, cancellationToken);
            communities = communitiesResponse.Hits.Select(hit => hit.Source).Where(c=>c.CloseReason == null).ToList();
            count = (int)communitiesResponse.Total;
        }
        
        var result = mapper.Map<List<GetAllCommunitiesWithSearchResponse>>(communities);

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

        var response = new PagedResponse<GetAllCommunitiesWithSearchResponse>(result, count, request.PageIndex, request.PageSize);
        return response;
    }
}