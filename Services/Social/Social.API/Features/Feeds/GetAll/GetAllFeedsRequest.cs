using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Feeds.GetAll;

public class GetAllFeedsRequest(Guid accountId, ElasticPostFilterType? postFilterType, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<GetAllFeedsResponse>>
{
    public Guid AccountId { get; } = accountId;
    public ElasticPostFilterType? PostFilterType { get; } = postFilterType;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}