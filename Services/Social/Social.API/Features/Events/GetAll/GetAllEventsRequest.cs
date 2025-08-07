using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Enums;

namespace Social.API.Features.Events.GetAll;

public class GetAllEventsRequest(Guid accountId, EventFilterType filterType, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<GetAllEventsResponse>>
{
    public Guid AccountId { get; } = accountId;
    public EventFilterType FilterType { get; } = filterType;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}