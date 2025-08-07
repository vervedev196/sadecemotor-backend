using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Specifications.PostLikes;
using Social.Data.Relational.Specifications.Posts;
using Social.Data.Relational.Interfaces;

namespace Social.API.Features.Posts.Dislikes;

public class DislikePostRequestHandler(IPostRepository postRepository, IPostLikeRepository postLikeRepository, IBus bus) : IRequestHandler<DislikePostRequest>
{
    public async Task Handle(DislikePostRequest request, CancellationToken cancellationToken)
    {
        var hasPostSpecification = new GetPostByIdSpecification(request.PostId);
        var hasPost = postRepository.Any(hasPostSpecification);

        if (!hasPost)
        {
            throw new PostNotFoundException(ErrorMessages.PostNotFound);
        }

        var likeSpecification = new GetPostLikeByAccountIdSpecification(request.AccountId, request.PostId);
        var like = postLikeRepository.Get(likeSpecification);

        if (like == null)
        {
            return;
        }

        postLikeRepository.Remove(like);
        await postLikeRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new PostUpdated(request.PostId), cancellationToken);
    }
}