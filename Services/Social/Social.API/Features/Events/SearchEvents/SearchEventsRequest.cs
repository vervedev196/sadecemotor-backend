using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Enums;

namespace Social.API.Features.Events.SearchEvents;

public class SearchEventsRequest(Guid accountId, string? keyword, EventFilterType filterType, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<SearchEventsResponse>>
{
    public Guid AccountId { get; } = accountId;
    public string? Keyword { get; } = keyword;
    public EventFilterType FilterType { get; } = filterType;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}