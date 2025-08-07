using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.GetAll;

public class GetAllCommunitiesRequestHandler(ICommunityRepository communityRepository, IMapper mapper) : IRequestHandler<GetAllCommunitiesRequest, PagedResponse<GetAllCommunitiesResponse>>
{
    public Task<PagedResponse<GetAllCommunitiesResponse>> Handle(GetAllCommunitiesRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var communitiesSpecification = new GetAllCommunitiesSpecification(request.CommunityListType, pageIndex, request.PageSize, "AccountCommunities");
        var communities = communityRepository.GetAll(communitiesSpecification).ToList();
        var count = communityRepository.Count(communitiesSpecification);

        var result = mapper.Map<List<GetAllCommunitiesResponse>>(communities);

        foreach (var data in result)
        {
            var community = communities.FirstOrDefault(p => p.CommunityId == data.Id);
            if (community == null)
            {
                continue;
            }

            data.Joined = community.AccountCommunities.Any(account => account.AccountId == request.AccountId &&
                                                                      account.AcceptanceStatus == CommunityAcceptanceType.Accepted);

            data.Avatars = community.AccountCommunities.Where(account => account.AcceptanceStatus == CommunityAcceptanceType.Accepted && !string.IsNullOrWhiteSpace(account.ProfilePictureUrl))
                .Select(account => account.ProfilePictureUrl.ToAbsoluteUrl())
                .ToList();
        }
        
        //result = result.OrderByDescending(p => p.MembersCount).ToList();

        var response = new PagedResponse<GetAllCommunitiesResponse>(result, count, request.PageIndex, request.PageSize);
        return Task.FromResult(response);
    }
}