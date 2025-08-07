using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.GetComplainedEvents;

public class GetComplainedEventsRequest(Guid? eventId, int pageIndex, int pageSize) : IRequest<PagedResponse<GetComplainedEventsResponse>>
{
    public Guid? EventId { get; } = eventId;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}