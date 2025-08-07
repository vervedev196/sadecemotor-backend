using AutoMapper;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Posts;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Posts.Create;

public class CreatePostRequestHandler(
    IPostRepository postRepository,
    IAccountCommunityRepository accountCommunityRepository,
    ICommunityRepository communityRepository,
    IClassifiedAdPostRepository classifiedAdPostRepository,
    IPostCommunityRepository postCommunityRepository,
    IPostMediaRepository postMediaRepository,
    IBus bus,
    IMapper mapper)
    : IRequestHandler<CreatePostRequest, SadeceMotor.Shared.Models.Response<CreatePostResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<CreatePostResponse>> Handle(CreatePostRequest request, CancellationToken cancellationToken)
    {
        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var fullName = $"{identity.FirstName} {identity.LastName}";
        var publicPost = new Post(request.AccountId, request.Content, request.ShareType, fullName, identity.ImageUrl, identity.UserName);
        publicPost.ChangePostType(PostFilterType.Post);

        if (request.Listing != null)
        {
            publicPost.ChangePostType(PostFilterType.Listing);
            var classifiedAdPost = new ClassifiedAdPost
            (
                publicPost.PostId,
                request.Listing.Id.Value,
                request.Listing.ClassifiedAdNumber,
                request.Listing.Title,
                request.Listing.Slug,
                request.Listing.Url,
                request.Listing.Price,
                request.Listing.Currency,
                request.CreatedBy
            );
            classifiedAdPost.ChangeTags(request.Listing.Tags);
            classifiedAdPost.ChangeImages(request.Listing.Images);
            classifiedAdPostRepository.Add(classifiedAdPost);
        }

        postRepository.Add(publicPost);

        if (request is { Medias: { Count: > 0 }, Listing: null })
        {
            postMediaRepository.AddRange(request.Medias.Select(media => new PostMedia(publicPost.PostId, null, media)));
        }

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

                var hasAccountCommunitySpecification = new GetAccountCommunitySpecification(request.AccountId, communityId, CommunityAcceptanceType.Accepted);
                var hasAccountCommunity = accountCommunityRepository.Any(hasAccountCommunitySpecification);

                if (!hasAccountCommunity)
                {
                    throw new ForbiddenException($"Community: {community.Name} - {ErrorMessages.Forbidden}");
                }

                var postId = publicPost.PostId;

                if (community.PrivacyType == CommunityPrivacyType.Private)
                {
                    var privatePost = new Post(request.AccountId, request.Content, PostShareType.PrivateCommunity, fullName, identity.ImageUrl, identity.UserName);
                    privatePost.ChangePostType(PostFilterType.Post);

                    postRepository.Add(privatePost);
                    postId = privatePost.PostId;

                    if (request is { Medias: { Count: > 0 }, Listing: null })
                    {
                        postMediaRepository.AddRange(request.Medias.Select(media => new PostMedia(postId, null, media)));
                    }

                    if (request.Listing != null)
                    {
                        privatePost.ChangePostType(PostFilterType.Listing);
                        var privateClassifiedAdPost = new ClassifiedAdPost
                        (
                            privatePost.PostId,
                            request.Listing.Id.Value,
                            request.Listing.ClassifiedAdNumber,
                            request.Listing.Title,
                            request.Listing.Slug,
                            request.Listing.Url,
                            request.Listing.Price,
                            request.Listing.Currency,
                            request.CreatedBy
                        );
                        privateClassifiedAdPost.ChangeTags(request.Listing.Tags);
                        privateClassifiedAdPost.ChangeImages(request.Listing.Images);
                        classifiedAdPostRepository.Add(privateClassifiedAdPost);
                    }

                    posts.Add(postId);
                }

                var postCommunity = new PostCommunity(postId, communityId);
                postCommunityRepository.Add(postCommunity);

                posts.Add(postId);
            }
        }


        await postRepository.SaveAsync(cancellationToken);

        foreach (var postId in posts)
        {
            await bus.Publish(new PostCreated(postId), cancellationToken);
        }

        var result = mapper.Map<CreatePostResponse>(request);

        var response = new SadeceMotor.Shared.Models.Response<CreatePostResponse>(result);
        return response;
    }
}