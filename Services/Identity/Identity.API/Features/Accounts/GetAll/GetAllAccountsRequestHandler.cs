using AutoMapper;
using Identity.Data.ElasticSearch.Interfaces;
using Identity.Data.Relational.Interfaces;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.GetAll;

public class GetAllAccountsRequestHandler(IElasticAccountRepository elasticAccountRepository, IAccountRepository accountRepository, IMapper mapper) : IRequestHandler<GetAllAccountsRequest, PagedResponse<GetAllAccountsResponse>>
{
    public async Task<PagedResponse<GetAllAccountsResponse>> Handle(GetAllAccountsRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var accounts = await elasticAccountRepository.Search(request.SearchTerm, request.FilterOrderType, pageIndex, request.PageSize);
        var count = accounts.Total;
        
        var result = mapper.Map<List<GetAllAccountsResponse>>(accounts.Hits.Select(hit=>hit.Source));
        var response = new PagedResponse<GetAllAccountsResponse>(result, (int)count, request.PageIndex, request.PageSize);

        return response;
    }
}