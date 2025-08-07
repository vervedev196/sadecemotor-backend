using Nest;
using Social.Data.ElasticSearch.Abstractions;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Enums;

namespace Social.Data.ElasticSearch.Interfaces;

public interface IElasticEventRepository : IElasticGenericRepository<Event, Guid>
{
    Task<ISearchResponse<Event>> Search(string keyword, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Event>> GetPopularEvents(EventSortType sortType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Event>> GetEvents(EventFilterType filter, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Event>> SearchEvents(EventFilterType filter, string? keyword, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Event>> GetMyEvents(Guid accountId, EventFilterType filter, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Event>> GetEventById(Guid eventId, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Event>> GetEventPosts(Guid eventId, int pageIndex = 0, int pageSize= 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Event>> GetEventPostById(Guid eventId, Guid eventPostId, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Event>> GetEventByDate(DateTime date, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Event>> GetJoinedEvents(Guid accountId, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
}