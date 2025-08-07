using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.PendingJoinRequests;

public class PendingJoinRequestHandler(ICommunityRepository communityRepository, IAccountCommunityRepository accountCommunityRepository, IMapper mapper)
    : IRequestHandler<PendingJoinRequest, Response<List<PendingJoinResponse>>>
{
    public Task<Response<List<PendingJoinResponse>>> Handle(PendingJoinRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommentNotFound);
        }

        if (community.OwnerId != request.AccountId)
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        var accountCommunitySpecification = new GetAccountCommunitySpecification(request.CommunityId, CommunityAcceptanceType.Pending);
        var accountCommunities = accountCommunityRepository.GetAll(accountCommunitySpecification);
        
        var result = mapper.Map<List<PendingJoinResponse>>(accountCommunities);
        var response = new Response<List<PendingJoinResponse>>(result);

        return Task.FromResult(response);
    }
}