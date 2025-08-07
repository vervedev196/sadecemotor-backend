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
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.Share;

public class ShareEventRequestHandler(
    MassTransit.IBus bus,
    IAccountCommunityRepository accountCommunityRepository,
    ICommunityRepository communityRepository,
    IEventRepository eventRepository,
    IPostRepository postRepository,
    IPostCommunityRepository postCommunityRepository) : IRequestHandler<ShareEventRequest, Response<ShareEventResponse>>
{
    public async Task<Response<ShareEventResponse>> Handle(ShareEventRequest request, CancellationToken cancellationToken)
    {
        var eventSpecification = new GetEventByIdSpecification(request.EventId);
        var @event = eventRepository.Get(eventSpecification);

        if (@event == null)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var fullName = $"{identity.FirstName} {identity.LastName}";
        var publicPost = new Post(request.AccountId, request.Message, PostShareType.Public, fullName, identity.ImageUrl, identity.UserName);
        publicPost.ChangePostType(PostFilterType.Event);
        publicPost.ChangeEventId(@event.EventId);
        postRepository.Add(publicPost);

        var posts = new List<Guid> { publicPost.PostId };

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

                var postId = publicPost.PostId;

                if (community.PrivacyType == CommunityPrivacyType.Private)
                {
                    var privatePost = new Post(request.AccountId, request.Message, PostShareType.PrivateCommunity, fullName, identity.ImageUrl, identity.UserName);
                    privatePost.ChangePostType(PostFilterType.Event);
                    privatePost.ChangeEventId(@event.EventId);
                    postRepository.Add(privatePost);

                    postId = privatePost.PostId;
                }

                var postCommunity = new PostCommunity(postId, communityId);
                postCommunityRepository.Add(postCommunity);

                var postExist = posts.Contains(postId);
                if (!postExist)
                {
                    posts.Add(postId);
                }
            }
        }

        await postRepository.SaveAsync(cancellationToken);
        foreach (var postId in posts)
        {
            await bus.Publish(new PostCreated(postId), cancellationToken);
            await bus.Publish(new PostShared(postId, @event.OwnerId, identity.ImageUrl.ToAbsoluteUrl()), cancellationToken);
        }

        var result = new ShareEventResponse
        {
            PostId = publicPost.PostId,
            Message = request.Message,
            Communities = request.Communities
        };

        var response = new Response<ShareEventResponse>(result);
        return response;
    }
}