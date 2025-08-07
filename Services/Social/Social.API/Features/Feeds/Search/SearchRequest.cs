using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Feeds.Search;

public class SearchRequest(Guid accountId, string keyword) : IRequest<Response<SearchResponse>>
{
    public Guid AccountId { get; } = accountId;
    public string Keyword { get; } = keyword;
}