using MediatR;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.KickMember;

public class KickMemberRequestHandler(MassTransit.IBus bus, ICommunityRepository communityRepository, IAccountCommunityRepository accountCommunityRepository) : IRequestHandler<KickMemberRequest>
{
    public async Task Handle(KickMemberRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        var accountCommunitySpecification = new GetAccountCommunitySpecification(request.KickAccountId, request.CommunityId);
        var accountCommunity = accountCommunityRepository.Get(accountCommunitySpecification);

        if (accountCommunity == null)
        {
            throw new AccountCommunityNotFoundException(ErrorMessages.AccountCommunityNotFound);
        }

        if (community.OwnerId != request.AccountId)
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }
        
        if (community.OwnerId == request.KickAccountId)
        {
            throw new OwnerAccountCannotRejectHimselfException(ErrorMessages.OwnerAccountCannotRejectHimself);
        }

        accountCommunityRepository.Remove(accountCommunity);
        await accountCommunityRepository.SaveAsync(cancellationToken);
        await bus.Publish(new CommunityUpdated(request.CommunityId), cancellationToken);
        await bus.Publish(new CommunityNotificationSettingsDeleted(request.KickAccountId, request.CommunityId), cancellationToken);
        await bus.Publish(new LeftFromCommunity(request.CommunityId, community.Name, request.KickAccountId, community.LogoUrl), cancellationToken);
    }
}