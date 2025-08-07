using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.GetById;

public class GetCommunityByIdRequestHandler(ICommunityRepository communityRepository, IMapper mapper) : IRequestHandler<GetCommunityByIdRequest, Response<GetCommunityByIdResponse>>
{
    public Task<Response<GetCommunityByIdResponse>> Handle(GetCommunityByIdRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId, "AccountCommunities");
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        var result = mapper.Map<GetCommunityByIdResponse>(community);
        result.IsModerator = community.OwnerId == request.AccountId;
        result.MembersCount = community.AccountCommunities.Count(p => p.AcceptanceStatus == CommunityAcceptanceType.Accepted);
        result.Requested = community.AccountCommunities.Any(ac => ac.AccountId == request.AccountId && ac.AcceptanceStatus == CommunityAcceptanceType.Pending);
        result.Joined = community.AccountCommunities.Any(ac => ac.AccountId == request.AccountId && ac.AcceptanceStatus == CommunityAcceptanceType.Accepted);
        var response = new Response<GetCommunityByIdResponse>(result);

        return Task.FromResult(response);
    }
}