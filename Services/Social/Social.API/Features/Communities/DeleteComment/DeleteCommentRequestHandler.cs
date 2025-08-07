using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Comments;
using Social.Data.Relational.Specifications.Communities;
using Social.Data.Relational.Specifications.PostCommunities;

namespace Social.API.Features.Communities.DeleteComment;

public class DeleteCommentRequestHandler(
    MassTransit.IBus bus,
    ICommunityRepository communityRepository,
    IPostCommunityRepository postCommunityRepository,
    ICommentRepository commentRepository) : IRequestHandler<DeleteCommentRequest>
{
    public async Task Handle(DeleteCommentRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        var postCommunitySpecification = new GetPostCommunityByPostIdSpecification(request.PostId, "Post");
        var postCommunity = postCommunityRepository.Get(postCommunitySpecification);

        if (postCommunity == null)
        {
            throw new PostNotFoundException(ErrorMessages.PostNotFound);
        }

        var commentSpecification = new GetCommentByIdSpecification(request.CommentId);
        var comment = commentRepository.Get(commentSpecification);

        if (comment == null)
        {
            throw new CommentNotFoundException(ErrorMessages.CommentNotFound);
        }

        if (!request.Role.Contains(RoleNames.SuperAdmin))
        {
            if (comment.AccountId != request.AccountId && postCommunity.Post.AccountId != request.AccountId && community.OwnerId != request.AccountId)
            {
                throw new ForbiddenException(ErrorMessages.Forbidden);
            }

            if (community.OwnerId == request.AccountId)
            {
                if (community.PrivacyType == CommunityPrivacyType.Public)
                {
                    throw new ForbiddenException(ErrorMessages.Forbidden);
                }

                if (postCommunity.Post.ShareType != PostShareType.PrivateCommunity)
                {
                    throw new ForbiddenException(ErrorMessages.Forbidden);
                }
            }
        }

        commentRepository.Remove(comment);
        await commentRepository.SaveAsync(cancellationToken);
        await bus.Publish(new PostUpdated(request.PostId), cancellationToken);
    }
}