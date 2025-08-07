using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;
using Social.Data.Relational.Specifications.PostCommunities;
using Social.Data.Relational.Specifications.Posts;

namespace Social.API.Features.Communities.DeletePost;

public class DeleteCommunityPostRequestHandler(MassTransit.IBus bus, IPostCommunityRepository postCommunityRepository, ICommunityRepository communityRepository, IPostRepository postRepository) : IRequestHandler<DeleteCommunityPostRequest>
{
    public async Task Handle(DeleteCommunityPostRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        var postSpecification = new GetPostByIdSpecification(request.PostId);
        var post = postRepository.Get(postSpecification);

        if (post == null)
        {
            throw new PostNotFoundException(ErrorMessages.PostNotFound);
        }

        if (post.AccountId != request.AccountId && community.OwnerId != request.AccountId && !request.Role.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        if (community.PrivacyType == CommunityPrivacyType.Public)
        {
            var postCommunitySpecification = new GetPostCommunityByPostIdSpecification(request.PostId);
            var postCommunity = postCommunityRepository.Get(postCommunitySpecification);

            if (postCommunity != null)
            {
                postCommunityRepository.Remove(postCommunity);
                await postCommunityRepository.SaveAsync(cancellationToken);
                await bus.Publish(new PostUpdated(request.PostId), cancellationToken);
            }
        }
        else
        {
            postRepository.Remove(post);
            await postRepository.SaveAsync(cancellationToken);
            await bus.Publish(new PostDeleted(request.PostId), cancellationToken);
        }
    }
}