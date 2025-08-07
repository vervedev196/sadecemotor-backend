using MassTransit;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.Consumer.Exceptions;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Events;

namespace Social.Consumer.Consumers.Events;

public class UpdateEventConsumer(IEventRepository eventRepository, IElasticEventRepository elasticEventRepository) : IConsumer<EventUpdated>
{
    public Task Consume(ConsumeContext<EventUpdated> context)
    {
        var eventSpecification = new GetEventByIdSpecification(context.Message.EventId,
            "AccountEvents",
            "EventPosts.PostLikes",
            "EventPosts.PostMedias",
            "EventPosts.Comments.ChildComments.CommentLikes",
            "EventPosts.Comments.CommentLikes");
        var @event = eventRepository.Get(eventSpecification);

        if (@event == null)
        {
            throw new DatabaseException("Event not found");
        }

        var elasticEvent = new Data.ElasticSearch.Entities.Event
        {
            Id = @event.EventId,
            Title = @event.Title,
            Description = @event.Description,
            Location = @event.Location,
            Latitude = @event.Latitude,
            Longitude = @event.Longitude,
            ImageUrl = @event.ImageUrl,
            CroppedImageUrl = @event.CroppedImageUrl,
            StartDate = @event.StartDate,
            EndDate = @event.EndDate,
            CreatedBy = @event.CreatedBy,
            CreatedAt = @event.CreatedUtc,
            OwnerId = @event.OwnerId,
            Type = (ElasticEventType)@event.Type,
            TotalPosts = @event.EventPosts?.Count ?? 0,
            TotalAccounts = @event.AccountEvents?.Count ?? 0,
            AccountEvents = @event.AccountEvents?.Select(account => new AccountEvent
            {
                Id = account.AccountEventId,
                AccountId = account.AccountId,
                FullName = account.AccountFullName,
                Username = account.UserName,
                ProfilePicture = account.ProfilePictureUrl
            }).ToList(),
            EventPosts = @event.EventPosts?.Select(eventPost => new EventPost
            {
                Id = eventPost.EventPostId,
                Content = eventPost.Content,
                PostMedias = eventPost.PostMedias?.Select(media => new PostMedia { Id = media.PostMediaId, Url = media.Url }).ToList(),
                Comments = eventPost.Comments?.Select(comment => new Comment
                {
                    Id = comment.CommentId,
                    AccountId = comment.AccountId,
                    Message = comment.Message,
                    ParentCommentId = comment.ParentCommentId,
                    FullName = comment.FullName,
                    Username = comment.Username,
                    ProfilePicture = comment.ProfilePicture,
                    Comments = comment.ChildComments?.Select(childComment => new Comment
                    {
                        Id = childComment.CommentId,
                        AccountId = childComment.AccountId,
                        FullName = childComment.FullName,
                        Username = childComment.Username,
                        ProfilePicture = childComment.ProfilePicture,
                        ParentCommentId = childComment.ParentCommentId,
                        Message = childComment.Message,
                        CommentLikes = childComment.CommentLikes?.Select(like => new CommentLike { Id = like.CommentLikeId, AccountId = like.AccountId, LikeDate = like.LikeDate }).ToList(),
                        CreatedAt = childComment.CreatedUtc
                    }).ToList(),
                    CommentLikes = comment.CommentLikes?.Select(like => new CommentLike { Id = like.CommentLikeId, AccountId = like.AccountId, LikeDate = like.LikeDate }).ToList(),
                    CreatedAt = comment.CreatedUtc
                }).ToList(),
                FullName = eventPost.FullName,
                AccountId = eventPost.AccountId,
                CreatedAt = eventPost.CreatedUtc,
                PostLikes = eventPost.PostLikes?.Select(like => new PostLike { Id = like.PostLikeId, AccountId = like.AccountId, LikeDate = like.LikeDate }).ToList(),
                ProfilePicture = eventPost.ProfilePicture,
                Username = eventPost.Username
            }).ToList()
        };

        elasticEventRepository.Update(elasticEvent);

        return Task.CompletedTask;
    }
}

public class UpdateEventConsumerDefinition : ConsumerDefinition<UpdateEventConsumer>
{
    public UpdateEventConsumerDefinition()
    {
        EndpointName = "update_event";
        ConcurrentMessageLimit = 24;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<UpdateEventConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(2)));
    }
}