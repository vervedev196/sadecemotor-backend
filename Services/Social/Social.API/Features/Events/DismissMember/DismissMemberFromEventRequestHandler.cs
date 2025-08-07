using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountEvents;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.DismissMember;

public class DismissMemberFromEventRequestHandler(IBus bus, IEventRepository eventRepository, IAccountEventRepository accountEventRepository) : IRequestHandler<DismissMemberFromEventRequest>
{
    public async Task Handle(DismissMemberFromEventRequest request, CancellationToken cancellationToken)
    {
        var eventSpecification = new GetEventByIdSpecification(request.EventId);
        var @event = eventRepository.Get(eventSpecification);

        if (@event == null)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        if (@event.OwnerId != request.AccountId)
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        var accountEventSpecification = new GetAccountEventSpecification(request.EventId, request.RequestedAccountId);
        var accountEvent = accountEventRepository.Get(accountEventSpecification);
        
        if (accountEvent == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        if (request.AccountId == accountEvent.AccountId)
        {
            throw new OwnerAccountCannotRejectHimselfException(ErrorMessages.OwnerAccountCannotRemoveHimself);
        }

        accountEventRepository.Remove(accountEvent);
        await accountEventRepository.SaveAsync(cancellationToken);

        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);
        await bus.Publish(new LeftFromEvent(request.EventId, request.RequestedAccountId, @event.Title), cancellationToken);
    }
}