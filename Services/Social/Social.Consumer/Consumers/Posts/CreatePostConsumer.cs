using MassTransit;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.Consumer.Exceptions;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Posts;

namespace Social.Consumer.Consumers.Posts;

public class CreatePostConsumer(IPostRepository postRepository, IElasticPostRepository elasticPostRepository) : IConsumer<PostCreated>
{
    public Task Consume(ConsumeContext<PostCreated> context)
    {
        var postSpecification = new GetPostByIdSpecification(context.Message.PostId, 
            "Comments", 
            "PostCommunities.Community", 
            "PostLikes", 
            "PostMedias", 
            "ClassifiedAdPost", 
            "RoutePost",
            "Event");
        var post = postRepository.Get(postSpecification);

        if (post == null)
        {
            throw new DatabaseException($"PostId: {context.Message.PostId} not found");
        }
        
        List<PostCommunity> communities = [];
        if (post.PostCommunities != null)
        {
            communities = post.PostCommunities.Select(community => new PostCommunity { Id = community.Community.CommunityId, Name = community.Community.Name }).ToList();
        }

        List<PostMedia> postMedias = [];
        if (post.PostMedias != null)
        {
            postMedias = post.PostMedias.Select(media => new PostMedia { Id = media.PostMediaId, Url = media.Url }).ToList();
        }

        var discoverable = false;
        if (post.PostType == PostFilterType.Post && post.ShareType != PostShareType.PrivateCommunity)
        {
            discoverable = post.PostMedias?.Count > 0;
        }
        else if(post.PostType != PostFilterType.Post && post.ShareType != PostShareType.PrivateCommunity)
        {
            discoverable = post.PostType != PostFilterType.Post;
        }

        var data = new Post
        {
            Id = context.Message.PostId,
            AccountId = post.AccountId,
            EventId = post.EventId,
            Username = post.Username,
            FullName = post.FullName,
            ProfilePicture = post.ProfilePicture,
            Content = post.Content,
            PostLikes = [],
            Comments = [],
            PostCommunities = communities.ToList(),
            PostMedia = postMedias.ToList(),
            ShareType = (ElasticPostShareType)post.ShareType,
            PostType = (ElasticPostFilterType)post.PostType,
            Discoverable = discoverable,
            TotalShares = post.TotalShares,
            CreatedAt = post.CreatedUtc,
        };
        
        if (post.ClassifiedAdPost != null)
        {
            data.ClassifiedAd = new ClassifiedAdPost
            {
                Id = post.ClassifiedAdPost.ClassifiedAdPostId,
                ListingId = post.ClassifiedAdPost.ClassifiedAdId,
                Url = post.ClassifiedAdPost.Url,
                Slug = post.ClassifiedAdPost.Slug,
                Number = post.ClassifiedAdPost.Number,
                Price = post.ClassifiedAdPost.Price,
                Currency = post.ClassifiedAdPost.Currency,
                Images = post.ClassifiedAdPost.Images ?? [],
                Tags = post.ClassifiedAdPost.Tags ?? [],
                Title = post.ClassifiedAdPost.Title,
            };
        }
        
        if (post.Event != null)
        {
            data.Event = new Data.ElasticSearch.Entities.Event
            {
                Id = post.Event.EventId,
                OwnerId = post.Event.OwnerId,
                CreatedAt = post.Event.CreatedUtc,
                CreatedBy = post.Event.CreatedBy,
                Description = post.Event.Description,
                StartDate = post.Event.StartDate,
                EndDate = post.Event.EndDate,
                Type = (ElasticEventType)post.Event.Type,
                Title = post.Event.Title,
                Location = post.Event.Location,
                Latitude = post.Event.Latitude,
                Longitude = post.Event.Longitude,
                ImageUrl = post.Event.ImageUrl,
                AccountEvents = [],
                EventPosts = []
            };
        }
        
        elasticPostRepository.Create(data);
        
        return Task.CompletedTask;
    }
}

public class CreatePostConsumerDefinition : ConsumerDefinition<CreatePostConsumer>
{
    public CreatePostConsumerDefinition()
    {
        EndpointName = "create_post";
        ConcurrentMessageLimit = 24;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<CreatePostConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(2)));
    }
}