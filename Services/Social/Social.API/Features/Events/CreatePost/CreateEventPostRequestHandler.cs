using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;

namespace Social.API.Features.Events.CreatePost;

public class CreateEventPostRequestHandler(MassTransit.IBus bus, IEventPostRepository eventPostRepository, IPostMediaRepository postMediaRepository, IMapper mapper)
    : IRequestHandler<CreateEventPostRequest, Response<CreateEventPostResponse>>
{
    public async Task<Response<CreateEventPostResponse>> Handle(CreateEventPostRequest request, CancellationToken cancellationToken)
    {
        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var fullName = $"{identity.FirstName} {identity.LastName}";
        var eventPost = new EventPost(request.AccountId, request.EventId, request.Content, fullName, identity.ImageUrl, identity.UserName);
        eventPostRepository.Add(eventPost);

        if (request.Medias is { Count: > 0 })
        {
            postMediaRepository.AddRange(request.Medias.Select(media => new PostMedia(null, eventPost.EventPostId, media)));
        }

        await eventPostRepository.SaveAsync(cancellationToken);
        await bus.Publish(new EventUpdated(eventPost.EventId), cancellationToken);
        
        var result = mapper.Map<CreateEventPostResponse>(request);
        result.Id = eventPost.EventPostId;
        result.Medias = result.Medias?.Select(image => image.ToAbsoluteUrl()).ToList();

        var response = new Response<CreateEventPostResponse>(result);
        return response;
    }
}