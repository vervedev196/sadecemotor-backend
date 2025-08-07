using MassTransit;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.Consumer.Exceptions;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Posts;
using Social.Data.Relational.Enums;

namespace Social.Consumer.Consumers.Posts;

public class UpdatePostConsumer(IPostRepository postRepository, IElasticPostRepository elasticPostRepository) : IConsumer<PostUpdated>
{
    public Task Consume(ConsumeContext<PostUpdated> context)
    {
        var postSpecification = new GetPostByIdSpecification(context.Message.PostId,
            "Comments.ChildComments.CommentLikes",
            "Comments.CommentLikes",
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

        List<PostLike> postLikes = [];
        if (post.PostLikes != null)
        {
            postLikes = post.PostLikes.Select(like => new PostLike { Id = like.PostLikeId, AccountId = like.AccountId, LikeDate = like.LikeDate }).ToList();
        }

        List<Comment> comments = [];
        if (post.Comments != null)
        {
            comments = post.Comments
                .Where(p => !p.ParentCommentId.HasValue)
                .Select(comment => new Comment
                {
                    Id = comment.CommentId,
                    AccountId = comment.AccountId,
                    Message = comment.Message,
                    ParentCommentId = comment.ParentCommentId,
                    FullName = comment.FullName,
                    Username = comment.Username,
                    ProfilePicture = comment.ProfilePicture,
                    Comments = new List<Comment>(),
                    CommentLikes = comment.CommentLikes?.Select(like => new CommentLike { Id = like.CommentLikeId, AccountId = like.AccountId, LikeDate = like.LikeDate }).ToList(),
                    CreatedAt = comment.CreatedUtc
                }).ToList();

            var childComments = post.Comments.Where(p => p.ParentCommentId.HasValue).ToList();
            foreach (var childComment in childComments)
            {
                var parentComment = comments.Find(p => p.Id == childComment.ParentCommentId);
                if (parentComment != null)
                {
                    parentComment.Comments.Add(new Comment
                    {
                        Id = childComment.CommentId,
                        AccountId = childComment.AccountId,
                        Message = childComment.Message,
                        ParentCommentId = childComment.ParentCommentId,
                        FullName = childComment.FullName,
                        Username = childComment.Username,
                        ProfilePicture = childComment.ProfilePicture,
                        Comments = new List<Comment>(),
                        CommentLikes = childComment.CommentLikes?.Select(like => new CommentLike { Id = like.CommentLikeId, AccountId = like.AccountId, LikeDate = like.LikeDate }).ToList(),
                        CreatedAt = childComment.CreatedUtc
                    });
                }
            }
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
            PostLikes = postLikes.ToList(),
            Comments = comments.ToList(),
            PostCommunities = communities.ToList(),
            PostMedia = postMedias.ToList(),
            ShareType = (ElasticPostShareType)post.ShareType,
            PostType = (ElasticPostFilterType)post.PostType,
            TotalShares = post.TotalShares,
            Discoverable = discoverable,
            CreatedAt = post.CreatedUtc
        };

        if (post.ClassifiedAdPost != null)
        {
            data.ClassifiedAd = new ClassifiedAdPost
            {
                Id = post.ClassifiedAdPost.ClassifiedAdPostId,
                ListingId = post.ClassifiedAdPost.ClassifiedAdId,
                Slug = post.ClassifiedAdPost.Slug,
                Url = post.ClassifiedAdPost.Url,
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

        elasticPostRepository.Update(data);

        return Task.CompletedTask;
    }
}

public class UpdatePostConsumerDefinition : ConsumerDefinition<UpdatePostConsumer>
{
    public UpdatePostConsumerDefinition()
    {
        EndpointName = "update_post";
        ConcurrentMessageLimit = 24;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<UpdatePostConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(2)));
    }
}