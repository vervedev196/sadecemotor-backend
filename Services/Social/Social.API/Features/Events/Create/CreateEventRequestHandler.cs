using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using SadeceMotor.Shared.Contracts.Social.Posts;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Events.Create;

public class CreateEventRequestHandler(
    MassTransit.IBus bus,
    ICommunityRepository communityRepository,
    IAccountCommunityRepository accountCommunityRepository,
    IAccountEventRepository accountEventRepository,
    IPostRepository postRepository,
    IPostCommunityRepository postCommunityRepository,
    IEventRepository eventRepository,
    IMapper mapper) : IRequestHandler<CreateEventRequest, Response<CreateEventResponse>>
{
    public async Task<Response<CreateEventResponse>> Handle(CreateEventRequest request, CancellationToken cancellationToken)
    {
        if (!request.StartDate.HasValue || request.StartDate.Value < DateTime.UtcNow)
        {
            throw new EventStartDateNotValidException(ErrorMessages.EventStartDateNotValid);
        }
        
        if (!request.EndDate.HasValue || request.EndDate.Value < DateTime.UtcNow)
        {
            throw new EventEndDateNotValidException(ErrorMessages.EventEndDateNotValid);
        }
        
        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var fullName = $"{identity.FirstName} {identity.LastName}";
        var @event = new Event(request.Title, request.Description, request.Location, request.ImageUrl, request.StartDate, request.EndDate, request.CreatedBy);
        @event.ChangeOwner(request.AccountId);
        @event.ChangeType(request.Type);
        @event.ChangeLocation(request.Latitude, request.Longitude);
        eventRepository.Add(@event);

        var accountEvent = new AccountEvent(request.AccountId, @event.EventId, fullName, identity.UserName, identity.ImageUrl);
        accountEventRepository.Add(accountEvent);

        var publicPost = new Post(request.AccountId, request.Description, PostShareType.Public, fullName, identity.ImageUrl, identity.UserName);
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
                    var privatePost = new Post(request.AccountId, request.Description, PostShareType.PrivateCommunity, fullName, identity.ImageUrl, identity.UserName);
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

        await eventRepository.SaveAsync(cancellationToken);
        await bus.Publish(new EventCreated(@event.EventId), cancellationToken);
        foreach (var postId in posts)
        {
            await bus.Publish(new PostCreated(postId), cancellationToken);
        }

        var result = mapper.Map<CreateEventResponse>(@event);
        var response = new Response<CreateEventResponse>(result);

        return response;
    }
}