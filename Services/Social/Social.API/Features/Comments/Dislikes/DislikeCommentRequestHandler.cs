using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Specifications.CommentLikes;
using Social.Data.Relational.Specifications.Comments;
using Social.Data.Relational.Interfaces;

namespace Social.API.Features.Comments.Dislikes;

public class DislikeCommentRequestHandler(ICommentRepository commentRepository, ICommentLikeRepository commentLikeRepository, IBus bus) : IRequestHandler<DislikeCommentRequest>
{
    public async Task Handle(DislikeCommentRequest request, CancellationToken cancellationToken)
    {
        var commentSpecification = new GetCommentByIdSpecification(request.CommentId);
        var comment = commentRepository.Get(commentSpecification);

        if (comment == null)
        {
            throw new CommentNotFoundException(ErrorMessages.CommentNotFound);
        }

        var likeSpecification = new GetCommentLikeByAccountIdSpecification(request.AccountId, request.CommentId);
        var like = commentLikeRepository.Get(likeSpecification);

        if (like == null)
        {
            return;
        }

        commentLikeRepository.Remove(like);
        await commentLikeRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new PostUpdated(comment.PostId!.Value), cancellationToken);
    }
}