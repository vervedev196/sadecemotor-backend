using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.JoinedEvents;

public class JoinedEventRequest(Guid accountId, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<JoinedEventResponse>>
{
    public Guid AccountId { get; } = accountId;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get;} = pageSize;
}