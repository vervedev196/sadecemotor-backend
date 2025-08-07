using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Enums;

namespace Social.API.Features.Communities.GetAllWithSearch;

public class GetAllCommunitiesWithSearchRequest : IRequest<PagedResponse<GetAllCommunitiesWithSearchResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ElasticCommunityListType CommunityListType { get; set; }

    public string? Keyword { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}