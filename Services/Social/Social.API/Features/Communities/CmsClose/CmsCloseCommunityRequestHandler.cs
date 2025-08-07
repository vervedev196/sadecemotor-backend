using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.CmsClose;

public class CmsCloseCommunityRequestHandler(MassTransit.IBus bus, ICommunityRepository communityRepository)
    : IRequestHandler<CmsCloseCommunityRequest>
{
    public async Task Handle(CmsCloseCommunityRequest request, CancellationToken cancellationToken)
    {
        if (!request.Role.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        community.Close(request.Reason);
        community.DeletedBy = request.DeletedBy;

        communityRepository.Remove(community);
        await communityRepository.SaveAsync(cancellationToken);
        await bus.Publish(new CommunityDeleted(request.CommunityId), cancellationToken);
    }
}