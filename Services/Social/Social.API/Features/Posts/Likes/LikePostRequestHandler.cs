using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Posts;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Specifications.PostLikes;
using Social.Data.Relational.Specifications.Posts;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;

namespace Social.API.Features.Posts.Likes;

public class LikePostRequestHandler(IPostRepository postRepository, IPostLikeRepository postLikeRepository, IBus bus) : IRequestHandler<LikePostRequest>
{
    public async Task Handle(LikePostRequest request, CancellationToken cancellationToken)
    {
        var postSpecification = new GetPostByIdSpecification(request.PostId);
        var post = postRepository.Get(postSpecification);

        if (post == null)
        {
            throw new PostNotFoundException(ErrorMessages.PostNotFound);
        }
        
        if (post.AccountId == request.AccountId)
        {
            throw new PostLikeException(ErrorMessages.PostLike);
        }
        
        var hasPostLikeSpecification = new GetPostLikeByAccountIdSpecification(request.AccountId, request.PostId);
        var hasPostLike = postLikeRepository.Any(hasPostLikeSpecification);

        if (hasPostLike)
        {
            return;
        }

        var postLike = new PostLike(request.AccountId, request.PostId, null);
        postLikeRepository.Add(postLike);
        await postLikeRepository.SaveAsync(cancellationToken);
        
        var account = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        
        await bus.Publish(new PostUpdated(postLike.PostId!.Value), cancellationToken);
        await bus.Publish(new PostLiked(post.PostId, post.AccountId, $"{account.FirstName} {account.LastName}", account.ImageUrl.ToAbsoluteUrl()), cancellationToken);
    }
}