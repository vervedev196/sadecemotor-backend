using MediatR;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Contracts.Social.Communities;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.Join;

public class JoinCommunityRequestHandler(MassTransit.IBus bus, ICommunityRepository communityRepository, IAccountCommunityRepository accountCommunityRepository)
    : IRequestHandler<JoinCommunityRequest>
{
    public async Task Handle(JoinCommunityRequest request, CancellationToken cancellationToken)
    {
        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var fullName = $"{identity.FirstName} {identity.LastName}";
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
            accountCommunity = new AccountCommunity(request.AccountId, request.CommunityId, fullName, identity.UserName, identity.ImageUrl);
            if (community.PrivacyType == CommunityPrivacyType.Public)
            {
                accountCommunity.Accept();
                await bus.Publish(new CommunityJoined(request.CommunityId, community.Name, request.AccountId, community.LogoUrl ?? string.Empty), cancellationToken);
            }

            accountCommunityRepository.Add(accountCommunity);
            await accountCommunityRepository.SaveAsync(cancellationToken);
        }
        else
        {
            if (accountCommunity.AcceptanceStatus == CommunityAcceptanceType.Rejected)
            {
                accountCommunity.Update(fullName, identity.UserName, identity.ImageUrl, CommunityAcceptanceType.Pending);
                accountCommunityRepository.Update(accountCommunity);
                await accountCommunityRepository.SaveAsync(cancellationToken);
            }
        }

        await bus.Publish(new CommunityUpdated(request.CommunityId), cancellationToken);
        await bus.Publish(new CommunityNotificationSettingsCreated(request.AccountId, request.CommunityId), cancellationToken);
    }
}