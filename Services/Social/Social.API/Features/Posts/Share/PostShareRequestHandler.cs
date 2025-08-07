using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Posts;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;
using Social.Data.Relational.Specifications.Posts;

namespace Social.API.Features.Posts.Share;

public class PostShareRequestHandler(
    MassTransit.IBus bus,
    IPostRepository postRepository,
    IPostCommunityRepository postCommunityRepository,
    IAccountCommunityRepository accountCommunityRepository,
    ICommunityRepository communityRepository,
    IMapper mapper)
    : IRequestHandler<PostShareRequest, Response<PostShareResponse>>
{
    public async Task<Response<PostShareResponse>> Handle(PostShareRequest request, CancellationToken cancellationToken)
    {
        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var fullName = $"{identity.FirstName} {identity.LastName}";
        var postSpecification = new GetPostByIdSpecification(request.PostId, "Event", "ClassifiedAdPost", "RoutePost");
        var post = postRepository.Get(postSpecification);

        if (post == null)
        {
            throw new PostNotFoundException(ErrorMessages.PostNotFound);
        }

        var newPost = new Post(request.AccountId, request.Content, post.ShareType, fullName, identity.ImageUrl, identity.UserName);
        newPost.ChangePostType(post.PostType);
        if (post.EventId.HasValue)
        {
            newPost.ChangeEventId(post.EventId.Value);
        }
        else
        {
            throw new PostCannotBeSharedException(ErrorMessages.PostCannotBeShared);
        }

        post.IncreaseTotalShares();

        postRepository.Add(newPost);
        var posts = new List<Guid> { newPost.PostId };
        if (request.Communities != null)
        {
            var communities = request.Communities.Distinct().ToList();
            foreach (var communityId in communities)
            {
                var communitySpecification = new GetCommunityByIdSpecification(communityId);
                var community = communityRepository.Get(communitySpecification);

                if (community == null)
                {
                    throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
                }

                var hasAccountCommunitySpecification = new GetAccountCommunitySpecification(request.AccountId, communityId);
                var hasAccountCommunity = accountCommunityRepository.Any(hasAccountCommunitySpecification);

                if (!hasAccountCommunity)
                {
                    throw new ForbiddenException($"Community: {community.Name} - {ErrorMessages.Forbidden}");
                }

                var postId = newPost.PostId;

                if (community.PrivacyType == CommunityPrivacyType.Private)
                {
                    var privatePost = new Post(request.AccountId, request.Content, PostShareType.PrivateCommunity, fullName, identity.ImageUrl, identity.UserName);
                    privatePost.ChangePostType(PostFilterType.Post);

                    post.IncreaseTotalShares();
                    
                    postRepository.Add(privatePost);
                    postId = privatePost.PostId;

                    if (post.EventId.HasValue)
                    {
                        privatePost.ChangeEventId(post.EventId.Value);
                    }

                    posts.Add(postId);
                }


                var postCommunity = new PostCommunity(postId, communityId);
                postCommunityRepository.Add(postCommunity);

                posts.Add(postId);
            }
        }

        postRepository.Update(post);
        await postRepository.SaveAsync(cancellationToken);

        await bus.Publish(new PostUpdated(request.PostId), cancellationToken);

        foreach (var postId in posts)
        {
            await bus.Publish(new PostCreated(postId), cancellationToken);
            await bus.Publish(new PostShared(postId, post.AccountId, identity.ImageUrl.ToAbsoluteUrl()), cancellationToken);
        }

        var result = mapper.Map<PostShareResponse>(newPost);
        var response = new Response<PostShareResponse>(result);

        return response;
    }
}