using MassTransit;
using SadeceMotor.Shared.Constants;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Comments;
using Social.Data.Relational.Specifications.Posts;

namespace Social.API.Features.Comments.Delete;

public class DeletePostCommentRequestHandler(IBus bus, IPostRepository postRepository, ICommentRepository commentRepository) : IRequestHandler<DeletePostCommentRequest>
{
    public async Task Handle(DeletePostCommentRequest request, CancellationToken cancellationToken)
    {
        var postSpecification = new GetPostByIdSpecification(request.PostId);
        var post = postRepository.Get(postSpecification);

        if (post == null)
        {
            throw new PostNotFoundException(ErrorMessages.PostNotFound);
        }

        var commentSpecification = new GetCommentByIdSpecification(request.CommentId);
        var comment = commentRepository.Get(commentSpecification);

        if (comment == null)
        {
            throw new CommentNotFoundException(ErrorMessages.CommentNotFound);
        }

        if (comment.AccountId != request.AccountId && post.AccountId != request.AccountId && !request.Role.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        commentRepository.Remove(comment);
        await commentRepository.SaveAsync(cancellationToken);
        await bus.Publish(new PostUpdated(request.PostId), cancellationToken);
    }
}