using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountEvents;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.Leave;

public class LeaveEventRequestHandler(IEventRepository eventRepository, IAccountEventRepository accountEventRepository, IBus bus) : IRequestHandler<LeaveEventRequest>
{
    public async Task Handle(LeaveEventRequest request, CancellationToken cancellationToken)
    {
        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }
        
        var eventSpecification = new GetEventByIdSpecification(request.EventId);
        var @event = eventRepository.Get(@eventSpecification);

        if (@event == null)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        if (@event.OwnerId == request.AccountId)
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }
        
        if (@event.EndDate < DateTime.UtcNow)
        {
            throw new EventExpiredException(ErrorMessages.EventExpired);
        }

        var accountEventSpecification = new GetAccountEventSpecification(request.EventId, request.AccountId);
        var accountEvent = accountEventRepository.Get(accountEventSpecification);

        if (accountEvent == null)
        {
            return;
        }
        
        accountEventRepository.Remove(accountEvent);
        await accountEventRepository.SaveAsync(cancellationToken);
        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);
        await bus.Publish(new LeftFromEvent(request.EventId, request.AccountId, @event.Title), cancellationToken);
    }
}