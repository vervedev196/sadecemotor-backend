using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.Search;

public class SearchEventRequest(string keyword, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<SearchEventResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    public string Keyword { get; } = keyword;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}