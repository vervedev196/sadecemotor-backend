using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Feeds.GetFeedByAccountId;

public class GetFeedByAccountIdRequest(Guid accountId, Guid profileAccountId, ElasticProfileFeedFilterType filterType, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<GetFeedByAccountIdResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid ProfileAccountId { get; } = profileAccountId;
    public ElasticProfileFeedFilterType FilterType { get; } = filterType;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}