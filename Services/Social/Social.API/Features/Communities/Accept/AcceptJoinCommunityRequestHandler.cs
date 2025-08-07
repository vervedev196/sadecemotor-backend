using MediatR;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.Accept;

public class AcceptJoinCommunityRequestHandler(MassTransit.IBus bus, ICommunityRepository communityRepository, IAccountCommunityRepository accountCommunityRepository) : IRequestHandler<AcceptJoinCommunityRequest>
{
    public async Task Handle(AcceptJoinCommunityRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);
        
        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        if (community.OwnerId != request.AccountId)
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }
        
        var accountCommunitySpecification = new GetAccountCommunitySpecification(request.AcceptAccountId, request.CommunityId);
        var accountCommunity = accountCommunityRepository.Get(accountCommunitySpecification);

        if (accountCommunity == null)
        {
            throw new AccountCommunityNotFoundException(ErrorMessages.AccountCommunityNotFound);
        }
        
        accountCommunity.Accept();
        accountCommunityRepository.Update(accountCommunity);
        await accountCommunityRepository.SaveAsync(cancellationToken);
        await bus.Publish(new CommunityUpdated(request.CommunityId), cancellationToken);
        await bus.Publish(new CommunityJoinRequestApproved(request.CommunityId, community.Name, request.AcceptAccountId, community.LogoUrl ?? string.Empty), cancellationToken);
    }
}