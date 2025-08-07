using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Enums;

namespace Social.API.Features.Communities.SearchCommunity;

public class SearchCommunityRequest : IRequest<PagedResponse<SearchCommunityResponse>>
{
    public string Keyword { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public ElasticCommunityListType CommunityListType { get; set; }
    [JsonIgnore]public Guid AccountId { get; set; }
}