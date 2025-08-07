using MediatR;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.ChangeCoverLocation;

public class ChangeCoverLocationRequestHandler(MassTransit.IBus bus, ICommunityRepository communityRepository) : IRequestHandler<ChangeCoverLocationRequest>
{
    public async Task Handle(ChangeCoverLocationRequest request, CancellationToken cancellationToken)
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


        community.ChangeImagePosition(request.ImagePosition, request.ModifiedBy);
        communityRepository.Update(community);
        await communityRepository.SaveAsync(cancellationToken);
        await bus.Publish(new CommunityUpdated(request.CommunityId), cancellationToken);
    }
}