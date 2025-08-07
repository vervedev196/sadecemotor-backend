using MediatR;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.RemoveImage;

public class RemoveCommunityImageRequestHandler(MassTransit.IBus bus, ICommunityRepository communityRepository) : IRequestHandler<RemoveCommunityImageRequest>
{
    public async Task Handle(RemoveCommunityImageRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        if (request.CommunityImageType == RemoveCommunityImageType.Logo)
        {
            community.ChangeLogoUrl(null, null, request.ModifiedBy);
        }
        else
        {
            community.ChangeCoverImageUrl(null, null, request.ModifiedBy);
        }

        communityRepository.Update(community);
        await communityRepository.SaveAsync(cancellationToken);
        await bus.Publish(new CommunityUpdated(request.CommunityId), cancellationToken);
    }
}