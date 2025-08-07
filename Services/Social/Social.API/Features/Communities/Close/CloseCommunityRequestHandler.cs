using MediatR;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.Close;

public class CloseCommunityRequestHandler(MassTransit.IBus bus, ICommunityRepository communityRepository, IAccountCommunityRepository accountCommunityRepository)
    : IRequestHandler<CloseCommunityRequest>
{
    public async Task Handle(CloseCommunityRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        var accountCommunitySpecification = new GetAccountCommunitySpecification(request.AccountId, request.CommunityId);
        var accountCommunity = accountCommunityRepository.Get(accountCommunitySpecification);

        if (community.OwnerId != request.AccountId)
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        community.Close(request.Reason);
        community.DeletedBy = request.DeletedBy;
        accountCommunity.DeletedBy = request.DeletedBy;

        communityRepository.Remove(community);
        await communityRepository.SaveAsync(cancellationToken);
        await bus.Publish(new CommunityDeleted(request.CommunityId), cancellationToken);
    }
}