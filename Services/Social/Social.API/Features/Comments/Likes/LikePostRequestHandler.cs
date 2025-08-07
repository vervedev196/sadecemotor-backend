using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Specifications.CommentLikes;
using Social.Data.Relational.Specifications.Comments;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;

namespace Social.API.Features.Comments.Likes;

public class LikeCommentRequestHandler(ICommentRepository postRepository, ICommentLikeRepository postLikeRepository, IBus bus) : IRequestHandler<LikeCommentRequest>
{
    public async Task Handle(LikeCommentRequest request, CancellationToken cancellationToken)
    {
        var commentSpecification = new GetCommentByIdSpecification(request.CommentId);
        var comment = postRepository.Get(commentSpecification);

        if (comment == null)
        {
            throw new CommentNotFoundException(ErrorMessages.CommentNotFound);
        }

        var hasCommentLikeSpecification = new GetCommentLikeByAccountIdSpecification(request.AccountId, request.CommentId);
        var hasCommentLike = postLikeRepository.Any(hasCommentLikeSpecification);

        if (hasCommentLike)
        {
            return;
        }

        var postLike = new CommentLike(request.AccountId, request.CommentId);
        postLikeRepository.Add(postLike);
        await postLikeRepository.SaveAsync(cancellationToken);

        await bus.Publish(new PostUpdated(comment.PostId!.Value), cancellationToken);
    }
}