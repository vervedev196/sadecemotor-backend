using MediatR;
using SadeceMotor.Shared.Constants;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.Update;

public class UpdateCommunityRequestHandler(ICommunityRepository communityRepository) : IRequestHandler<UpdateCommunityRequest>
{
    public async Task Handle(UpdateCommunityRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);
        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }
        if (community.OwnerId != request.AccountId && request.Role != RoleNames.SuperAdmin)
        {
            throw new CommunityUnauthorizedException(ErrorMessages.CommunityUnauthorized);
        }

        community.Update(request.Name, request.LogoUrl, request.CoverUrl, request.Type, request.Description, request.ModifiedBy);
        communityRepository.Update(community);
        await communityRepository.SaveAsync(cancellationToken);
    }
}