using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Enums;

namespace Social.API.Features.Events.MyEvents;

public class MyEventsRequest(Guid accountId, EventFilterType filterType, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<MyEventsResponse>>
{
    public Guid AccountId { get; } = accountId;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
    public EventFilterType FilterType { get; } = filterType;
}