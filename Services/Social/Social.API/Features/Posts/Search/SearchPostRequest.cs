using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Posts.Search;

public class SearchPostRequest(string keyword,  ElasticPostFilterType postFilterType, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<SearchPostResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    public string Keyword { get; } = keyword;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
    public ElasticPostFilterType PostFilterType { get; } = postFilterType;
}