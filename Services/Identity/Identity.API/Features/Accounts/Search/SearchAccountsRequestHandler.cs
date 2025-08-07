using AutoMapper;
using Identity.Data.ElasticSearch.Interfaces;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.Search;

public class SearchAccountsRequestHandler(IElasticAccountRepository elasticAccountRepository, IMapper mapper) : IRequestHandler<SearchAccountsRequest, PagedResponse<SearchAccountsResponse>>
{
    public async Task<PagedResponse<SearchAccountsResponse>> Handle(SearchAccountsRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var accounts = await elasticAccountRepository.Search(request.SearchTerm, request.AccountType, request.AccountStatus, request.Gender, request.AccountPackages, request.AcceleratePlaces, request.StartDate, request.EndDate, pageIndex, request.PageSize);
        var count = accounts.Total;

        var result = mapper.Map<List<SearchAccountsResponse>>(accounts.Hits.Select(hit => hit.Source));
        var response = new PagedResponse<SearchAccountsResponse>(result, (int)count, request.PageIndex, request.PageSize);

        return response;
    }
}