using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.ElasticSearchReIndex;

public class ElasticSearchReIndexRequest : IRequest
{
}

public class ElasticSearchReIndexRequestHandler(IEventRepository eventRepository, IBus bus, IElasticEventRepository elasticEventRepository) : IRequestHandler<ElasticSearchReIndexRequest>
{
    public async Task Handle(ElasticSearchReIndexRequest request, CancellationToken cancellationToken)
    {
        var eventsSpecification = new GetAllEventsSpecification();
        var events = eventRepository.GetAll(eventsSpecification);

        foreach (var @event in events)
        {
            await bus.Publish(new EventCreated(@event.EventId), cancellationToken);
        }
    }
}