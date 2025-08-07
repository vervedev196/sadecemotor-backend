using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.Calendar;

public class EventCalendarRequest(Guid accountId) : IRequest<Response<List<EventCalendarResponse>>>
{
    public Guid AccountId { get; } = accountId;
}