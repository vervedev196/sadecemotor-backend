using MediatR;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Specifications.Communities;
using Social.Data.Relational.Interfaces;

namespace Social.API.Features.Communities.ChangeDescription;

public class ChangeDescriptionRequestHandler(MassTransit.IBus bus, ICommunityRepository communityRepository) : IRequestHandler<ChangeDescriptionRequest>
{
    public async Task Handle(ChangeDescriptionRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        community.ChangeDescription(request.Description, request.ModifiedBy);
        await communityRepository.SaveAsync(cancellationToken);
        await bus.Publish(new CommunityUpdated(request.CommunityId), cancellationToken);
    }
}