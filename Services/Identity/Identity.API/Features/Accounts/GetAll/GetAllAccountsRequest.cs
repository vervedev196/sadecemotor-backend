using Identity.Data.ElasticSearch.Entities;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.GetAll;

public class GetAllAccountsRequest(
    string searchTerm,
    ElasticOrderType filterOrderType = ElasticOrderType.DateDesc,
    int pageIndex = 1,
    int pageSize = 10) : IRequest<PagedResponse<GetAllAccountsResponse>>
{
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
    public string SearchTerm { get; } = searchTerm;
    public ElasticOrderType FilterOrderType { get; set; } = filterOrderType;
}