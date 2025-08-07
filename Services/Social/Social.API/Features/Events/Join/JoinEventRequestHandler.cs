using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountEvents;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.Join;

public class JoinEventRequestHandler(MassTransit.IBus bus, IEventRepository eventRepository, IAccountEventRepository accountEventRepository) : IRequestHandler<JoinEventRequest>
{
    public async Task Handle(JoinEventRequest request, CancellationToken cancellationToken)
    {
        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var fullName = $"{identity.FirstName} {identity.LastName}";
        var eventSpecification = new GetEventByIdSpecification(request.EventId);
        var @event = eventRepository.Get(eventSpecification);

        if (@event == null)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        var hasAccountEventSpecification = new GetAccountEventSpecification(request.EventId, request.AccountId);
        var hasAccountEvent = accountEventRepository.Any(hasAccountEventSpecification);

        if (hasAccountEvent)
        {
            return;
        }

        if (@event.EndDate < DateTime.UtcNow)
        {
            throw new EventExpiredException(ErrorMessages.EventExpired);
        }

        var accountEvent = new AccountEvent(request.AccountId, request.EventId, fullName, identity.UserName, identity.ImageUrl);
        accountEventRepository.Add(accountEvent);
        await accountEventRepository.SaveAsync(cancellationToken);
        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);
        await bus.Publish(new JoinedEvent(request.EventId, request.AccountId, @event.Title, @event.ImageUrl, @event.StartDate, @event.Location), cancellationToken);
    }
}