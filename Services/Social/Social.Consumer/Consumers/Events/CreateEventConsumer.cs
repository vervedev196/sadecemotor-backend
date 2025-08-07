using MassTransit;
using SadeceMotor.Shared.Contracts.Social.Events;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.Consumer.Exceptions;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Events;
using Social.Data.ElasticSearch.Entities;

namespace Social.Consumer.Consumers.Events;

public class CreateEventConsumer(IEventRepository eventRepository, IElasticEventRepository elasticEventRepository) : IConsumer<EventCreated>
{
    public async Task Consume(ConsumeContext<EventCreated> context)
    {
        var eventSpecification = new GetEventByIdSpecification(context.Message.EventId, "AccountEvents", "EventPosts");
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
                FullName = eventPost.FullName,
                AccountId = eventPost.AccountId,
                Comments = [],
                CreatedAt = eventPost.CreatedUtc,
                PostLikes = [],
                ProfilePicture = eventPost.ProfilePicture,
                Username = eventPost.Username,
            }).ToList()
        };
        elasticEventRepository.Create(elasticEvent);
    }
}

public class CreateEventConsumerDefinition : ConsumerDefinition<CreateEventConsumer>
{
    public CreateEventConsumerDefinition()
    {
        EndpointName = "create_event";
        ConcurrentMessageLimit = 24;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<CreateEventConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(2)));
    }
}