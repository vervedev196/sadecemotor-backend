using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Enums;

namespace Social.API.Features.Events.GetPopularEvents;

public class GetPopularEventsRequest : IRequest<PagedResponse<GetPopularEventsResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public EventSortType SortType { get; set; }

    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}