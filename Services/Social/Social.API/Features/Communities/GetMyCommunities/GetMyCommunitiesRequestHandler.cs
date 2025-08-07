using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.GetMyCommunities;

public class GetMyCommunitiesRequestHandler(ICommunityRepository communityRepository, IMapper mapper)
    : IRequestHandler<GetMyCommunitiesRequest, PagedResponse<GetMyCommunitiesResponse>>
{
    public Task<PagedResponse<GetMyCommunitiesResponse>> Handle(GetMyCommunitiesRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var myCommunitiesSpecification = new GetMyCommunitiesSpecification(request.AccountId, request.CommunityListType, request.IncludePending, pageIndex, request.PageSize, "AccountCommunities");
        var myCommunities = communityRepository.GetAll(myCommunitiesSpecification).ToList();
        var count = communityRepository.Count(myCommunitiesSpecification);

        var result = mapper.Map<List<GetMyCommunitiesResponse>>(myCommunities);
        foreach (var data in result)
        {
            var community = myCommunities.Find(p => p.CommunityId == data.Id);
            if (community != null)
            {
                data.MembersCount = community.AccountCommunities.Count(account => account.AcceptanceStatus == CommunityAcceptanceType.Accepted);
                data.Avatars = community.AccountCommunities.Where(account => account.AcceptanceStatus == CommunityAcceptanceType.Accepted && !string.IsNullOrWhiteSpace(account.ProfilePictureUrl))
                    .Select(account => account.ProfilePictureUrl?.ToAbsoluteUrl())
                    .ToList();
                data.Joined = community.AccountCommunities.Any(account => account.AccountId == request.AccountId && account.AcceptanceStatus == CommunityAcceptanceType.Accepted);
                data.IsOwner = community.OwnerId == request.AccountId;
            }
        }
        var response = new PagedResponse<GetMyCommunitiesResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}