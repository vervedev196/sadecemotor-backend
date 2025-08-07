using AutoMapper;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Discovers.GetAll;

public class GetAllDiscoversRequestHandler(IElasticPostRepository elasticPostRepository, IElasticClassifiedAdRepository elasticClassifiedAdRepository, IMapper mapper)
    : IRequestHandler<GetAllDiscoversRequest, Response<GetAllDiscoversResponse>>
{
    public async Task<Response<GetAllDiscoversResponse>> Handle(GetAllDiscoversRequest request, CancellationToken cancellationToken)
    {
        List<Post> posts = [];
        List<ClassifiedAd> classifiedAds = [];
        List<Guid> acceleratedIds = [];

        if (request is { FromListingDate: not null, DiscoverableType: DiscoverableType.Listing or DiscoverableType.All })
        {
            var pageSize = request.DiscoverableType == DiscoverableType.Listing ? 25 : 10;
            var acceleratedAdsResponse = await elasticClassifiedAdRepository.GetAcceleratedClassifiedAdsForDiscovery(0, 3, cancellationToken);
            if (acceleratedAdsResponse.Documents.Count > 0)
            {
                classifiedAds = acceleratedAdsResponse.Hits.Select(hit => hit.Source).ToList();
                acceleratedIds = classifiedAds.Select(p => p.Id).ToList();
            }

            pageSize -= classifiedAds.Count;
            var listingResponse = await elasticClassifiedAdRepository.GetByDate(request.FromListingDate.Value, pageSize, cancellationToken);
            classifiedAds.AddRange(listingResponse.Hits.Select(hit => hit.Source).ToList());
        }

        if (request is { FromPostDate: not null, DiscoverableType: DiscoverableType.Social or DiscoverableType.All })
        {
            var pageSize = request.DiscoverableType == DiscoverableType.Social ? 25 : 25 - classifiedAds.Count;
            var postResponse = await elasticPostRepository.GetFeedByDate(request.FromPostDate.Value, pageSize, cancellationToken);
            posts = postResponse.Hits.Select(hit => hit.Source).ToList();
        }

        if (request is { FromPostDate: not null, DiscoverableType: DiscoverableType.Liked })
        {
            var pageSize = 25;
            var postResponse = await elasticPostRepository.GetLikedPostsByDate(request.AccountId, request.FromPostDate.Value, pageSize, cancellationToken);
            posts = postResponse.Hits.Select(hit => hit.Source).ToList();
        }

        var result = new GetAllDiscoversResponse
        {
            PostReferenceDate = posts?.Count > 0 ? posts.MinBy(p => p.CreatedAt)?.CreatedAt : null,
            ListingReferenceDate = classifiedAds?.Count > 0 ? classifiedAds.MinBy(p => p.ApprovedAt)?.ApprovedAt : null,
            Posts = mapper.Map<List<GetAllDiscoversResponseSocial>>(posts)
        };

        if (classifiedAds?.Count > 0)
        {
            foreach (var classifiedAd in classifiedAds)
            {
                var customer = await IdentityGrpcClient.GetAccountById(classifiedAd.CustomerId, cancellationToken);
                var accelerated = acceleratedIds.Contains(classifiedAd.Id);
                
                result.Posts.Add(new GetAllDiscoversResponseSocial
                {
                    Id = null,
                    ListingId = classifiedAd.Id,
                    AccountId = classifiedAd.CustomerId,
                    FullName = $"{customer.FirstName} {customer.LastName}",
                    Username = customer.UserName,
                    ProfilePicture = customer.ImageUrl.ToAbsoluteUrl(),
                    PostType = ElasticPostFilterType.Listing,
                    Accelerated = accelerated,
                    ClassifiedAd = new ClassifiedAdPost
                    {
                        Id = classifiedAd.Id,
                        ListingId = classifiedAd.Id,
                        Currency = classifiedAd.Currency,
                        Price = classifiedAd.Price,
                        Title = classifiedAd.Title,
                        Images = classifiedAd.Media?.Select(image => image.Url?.ToAbsoluteUrl())?.ToList(),
                        Tags = classifiedAd.FeaturedMetadata?.Where(p => p.MetadataValue != null)?.Select(metadata => metadata.MetadataValue)?.ToList(),
                        Number = classifiedAd.ClassifiedAdNumber
                    },
                    CreatedAt = classifiedAd.ApprovedAt.Value
                });
            }
        }

        result.Posts = DeterminePostLikes(result.Posts, request.AccountId);

        var random = new Random();
        result.Posts = result.Posts.OrderBy(_ => random.Next()).ToList();

        var response = new Response<GetAllDiscoversResponse>(result);
        return response;
    }

    private List<GetAllDiscoversResponseSocial> DeterminePostLikes(List<GetAllDiscoversResponseSocial> posts, Guid accountId)
    {
        foreach (var post in posts)
        {
            if (post.PostLikes == null)
            {
                continue;
            }

            post.Likes = post.PostLikes.Count;
            post.HasLiked = post.PostLikes.Exists(like => like.AccountId == accountId);
        }

        return posts;
    }
}