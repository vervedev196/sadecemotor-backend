using MediatR;
using SadeceMotor.Shared.Contracts.Identity.Accounts;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.Reject;

public class RejectJoinCommunityRequestHandler(MassTransit.IBus bus, ICommunityRepository communityRepository, IAccountCommunityRepository accountCommunityRepository)
    : IRequestHandler<RejectJoinCommunityRequest>
{
    public async Task Handle(RejectJoinCommunityRequest request, CancellationToken cancellationToken)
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

        var accountCommunitySpecification = new GetAccountCommunitySpecification(request.RejectAccountId, request.CommunityId);
        var accountCommunity = accountCommunityRepository.Get(accountCommunitySpecification);

        if (accountCommunity == null)
        {
            throw new AccountCommunityNotFoundException(ErrorMessages.AccountCommunityNotFound);
        }

        if (accountCommunity.AccountId == community.OwnerId)
        {
            throw new OwnerAccountCannotRejectHimselfException(ErrorMessages.OwnerAccountCannotRejectHimself);
        }

        accountCommunity.Reject();
        accountCommunityRepository.Update(accountCommunity);
        await accountCommunityRepository.SaveAsync(cancellationToken);
        await bus.Publish(new CommunityUpdated(request.CommunityId), cancellationToken);
        await bus.Publish(new AccountUpdatedEvent(request.RejectAccountId), cancellationToken);
        await bus.Publish(new CommunityJoinRequestRejected(request.CommunityId, community.Name, request.RejectAccountId, community.LogoUrl), cancellationToken);
    }
}