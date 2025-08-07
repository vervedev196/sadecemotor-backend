using MediatR;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.Leave;

public class LeaveCommunityRequestHandler(MassTransit.IBus bus, ICommunityRepository communityRepository, IAccountCommunityRepository accountCommunityRepository) : IRequestHandler<LeaveCommunityRequest>
{
    public async Task Handle(LeaveCommunityRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);
        
        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }
        
        var accountCommunitySpecification = new GetAccountCommunitySpecification(request.AccountId, request.CommunityId);
        var accountCommunity = accountCommunityRepository.Get(accountCommunitySpecification);

        if (accountCommunity == null)
        {
            throw new AccountCommunityNotFoundException(ErrorMessages.AccountCommunityNotFound);
        }
        
        if (accountCommunity.AccountId == community.OwnerId)
        {
            throw new OwnerAccountCannotRejectHimselfException(ErrorMessages.OwnerAccountCannotRejectHimself);
        }
        
        accountCommunityRepository.Remove(accountCommunity);
        await accountCommunityRepository.SaveAsync(cancellationToken);
        await bus.Publish(new CommunityUpdated(request.CommunityId), cancellationToken);
        await bus.Publish(new CommunityNotificationSettingsDeleted(request.AccountId, request.CommunityId), cancellationToken);
        if (accountCommunity.AcceptanceStatus == CommunityAcceptanceType.Accepted)
            await bus.Publish(new LeftFromCommunity(request.CommunityId, community.Name, request.AccountId, community.LogoUrl), cancellationToken);
    }
}