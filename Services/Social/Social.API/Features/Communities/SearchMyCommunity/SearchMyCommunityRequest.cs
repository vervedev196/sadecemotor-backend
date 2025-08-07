using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Communities.SearchMyCommunity;

public class SearchMyCommunityRequest : IRequest<PagedResponse<SearchMyCommunityResponse>>
{
    public string Keyword { get; set; }
    [JsonIgnore] public Guid AccountId { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}