using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.GetCommunitiesByAccountId;

public class GetCommunitiesByAccountIdRequestHandler(ICommunityRepository communityRepository, IMapper mapper)
    : IRequestHandler<GetCommunitiesByAccountIdRequest, Response<List<GetCommunitiesByAccountIdResponse>>>
{
    public Task<Response<List<GetCommunitiesByAccountIdResponse>>> Handle(GetCommunitiesByAccountIdRequest request, CancellationToken cancellationToken)
    {
        var communitiesSpecification = new GetCommunitiesByAccountIdSpecification(request.RequestedAccountId, CommunityAcceptanceType.Accepted,  "AccountCommunities");
        var communities = communityRepository.GetAll(communitiesSpecification);
        
        var result = mapper.Map<List<GetCommunitiesByAccountIdResponse>>(communities);
        
        if (request.AccountId != Guid.Empty)
        {
            foreach (var data in result)
            {
                var community = communities.FirstOrDefault(p => p.CommunityId == data.Id);
                data.Joined = community.AccountCommunities.Any(account => account.AccountId == request.AccountId && 
                                                                          account.AcceptanceStatus == CommunityAcceptanceType.Accepted);
                
                data.MembersCount = community.AccountCommunities.Count(p => p.AcceptanceStatus == CommunityAcceptanceType.Accepted);
            }
        }
        
        var response = new Response<List<GetCommunitiesByAccountIdResponse>>(result);
        
        return Task.FromResult(response);
    }
}