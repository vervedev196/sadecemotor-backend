using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Posts;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.CreatePost;

public class CreateCommunityPostRequestHandler(
    IClassifiedAdPostRepository classifiedAdPostRepository,
    ICommunityRepository communityRepository,
    IPostRepository postRepository,
    IPostCommunityRepository postCommunityRepository,
    IPostMediaRepository postMediaRepository,
    IMapper mapper,
    MassTransit.IBus bus)
    : IRequestHandler<CreateCommunityPostRequest, Response<CreateCommunityPostResponse>>
{
    public async Task<Response<CreateCommunityPostResponse>> Handle(CreateCommunityPostRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId, "AccountCommunities");
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        var hasMember = community.AccountCommunities.Any(account => account.AccountId == request.AccountId && account.AcceptanceStatus == CommunityAcceptanceType.Accepted);
        if (!hasMember)
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }
        
        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var fullName = $"{identity.FirstName} {identity.LastName}";
        var shareType = community.PrivacyType == CommunityPrivacyType.Public ? PostShareType.PublicCommunity : PostShareType.PrivateCommunity;
        var post = new Post(request.AccountId, request.Content, shareType, fullName, identity.ImageUrl, identity.UserName);
        post.ChangePostType(PostFilterType.Post);
        
        if (request.Listing != null)
        {
            post.ChangePostType(PostFilterType.Listing);
            var classifiedAdPost = new ClassifiedAdPost(post.PostId, request.Listing.Id.Value, request.Listing.ClassifiedAdNumber, request.Listing.Title, request.Listing.Slug, request.Listing.Url, request.Listing.Price, request.Listing.Currency, request.CreatedBy);
            classifiedAdPost.ChangeImages(request.Listing.Images);
            classifiedAdPost.ChangeTags(request.Listing.Tags);
            classifiedAdPostRepository.Add(classifiedAdPost);
        }

        var postCommunity = new PostCommunity(post.PostId, request.CommunityId);
        postCommunityRepository.Add(postCommunity);
        
        if (request.Medias is { Count: > 0 })
        {
            postMediaRepository.AddRange(request.Medias.Select(media => new PostMedia(post.PostId, null, media)));
        }
        
        postRepository.Add(post);
        await postRepository.SaveAsync(cancellationToken);
        await bus.Publish(new PostCreated(post.PostId), cancellationToken);

        var result = mapper.Map<CreateCommunityPostResponse>(request);
        result.Id = post.PostId;

        var response = new Response<CreateCommunityPostResponse>(result);
        return response;
    }
}