using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.GetById;

public class GetEventByIdRequest(Guid accountId, Guid eventId) : IRequest<Response<GetEventByIdResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
}