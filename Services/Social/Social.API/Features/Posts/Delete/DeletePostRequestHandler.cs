using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Specifications.Posts;
using Social.Data.Relational.Interfaces;

namespace Social.API.Features.Posts.Delete;

public class DeletePostRequestHandler(MassTransit.IBus bus, IPostRepository postRepository) : IRequestHandler<DeletePostRequest>
{
    public async Task Handle(DeletePostRequest request, CancellationToken cancellationToken)
    {
        var postSpecification = new GetPostByIdSpecification(request.PostId);
        var post = postRepository.Get(postSpecification);

        if (post == null)
        {
            throw new PostNotFoundException(ErrorMessages.PostNotFound);
        }

        if (post.AccountId != request.AccountId && !request.Role.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }
        
        postRepository.Remove(post);
        await postRepository.SaveAsync(cancellationToken);
        await bus.Publish(new PostDeleted(request.PostId), cancellationToken);
    }
}