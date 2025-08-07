using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.BusinessAccounts.GetBusinessAccountsBySearchTerm;

public class GetBusinessAccountsBySearchTermRequest(
    string searchTerm,
    int pageIndex = 1,
    int pageSize = 10) : IRequest<PagedResponse<GetBusinessAccountsBySearchTermResponse>>
{
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
    public string SearchTerm { get; } = searchTerm;
}