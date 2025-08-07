using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.Complain;

public class ComplainEventRequestHandler(IEventComplainRepository eventComplainRepository, IMapper mapper) : IRequestHandler<ComplainEventRequest, Response<ComplainEventResponse>>
{
    public async Task<Response<ComplainEventResponse>> Handle(ComplainEventRequest request, CancellationToken cancellationToken)
    {
        var existingEventComplaintSpecification = new GetEventComplainSpecification(request.EventId, request.Reason, request.CreatedBy);
        var existingComplaint = eventComplainRepository.Any(existingEventComplaintSpecification);
        if (existingComplaint)
        {
            throw new DuplicateEventComplaintException(ErrorMessages.DuplicateEventComplaint);
        }
        
        var complain = new EventComplain(request.EventId, request.AccountId, request.Reason, request.CreatedBy);
        eventComplainRepository.Add(complain);
        await eventComplainRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<ComplainEventResponse>(complain);
        var response = new Response<ComplainEventResponse>(result);

        return response;
    }
}