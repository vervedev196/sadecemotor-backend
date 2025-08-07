using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.Recommended;

public class RecommendedCommunityRequestHandler(ICommunityRepository communityRepository, IMapper mapper) : IRequestHandler<RecommendedCommunityRequest, PagedResponse<RecommendedCommunityResponse>>
{
    public Task<PagedResponse<RecommendedCommunityResponse>> Handle(RecommendedCommunityRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var communitiesSpecification = new GetRecommendedCommunitiesSpecification(request.AccountId, request.CommunityId, request.CommunityListType, pageIndex, request.PageSize, "AccountCommunities");
        var communities = communityRepository.GetAll(communitiesSpecification);
        var count = communityRepository.Count(communitiesSpecification);

        var result = mapper.Map<List<RecommendedCommunityResponse>>(communities);
        
        foreach (var data in result)
        {
            var community = communities.FirstOrDefault(p => p.CommunityId == data.Id);
            if (community == null)
            {
                continue;
            }
            data.Avatars = community.AccountCommunities.Where(account => account.AcceptanceStatus == CommunityAcceptanceType.Accepted && !string.IsNullOrWhiteSpace(account.ProfilePictureUrl))
                .Select(account => account.ProfilePictureUrl.ToAbsoluteUrl())
                .ToList();
        }
        var response = new PagedResponse<RecommendedCommunityResponse>(result, count, request.PageIndex, request.PageSize);
        return Task.FromResult(response);
    }
}