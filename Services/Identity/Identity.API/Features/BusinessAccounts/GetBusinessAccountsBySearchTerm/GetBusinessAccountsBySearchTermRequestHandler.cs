using AutoMapper;
using Identity.Data.ElasticSearch.Interfaces;
using Identity.Data.Relational.Interfaces;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.BusinessAccounts.GetBusinessAccountsBySearchTerm;

public class GetBusinessAccountsBySearchTermRequestHandler(IBusinessAccountRepository businessAccountRepository, IElasticBusinessAccountRepository elasticBusinessAccountRepository, IMapper mapper) : IRequestHandler<GetBusinessAccountsBySearchTermRequest, PagedResponse<GetBusinessAccountsBySearchTermResponse>>
{
    public async Task<PagedResponse<GetBusinessAccountsBySearchTermResponse>> Handle(GetBusinessAccountsBySearchTermRequest bySearchTermRequest, CancellationToken cancellationToken)
    {
        var pageIndex = bySearchTermRequest.PageIndex - 1;
        var businessAccounts = await elasticBusinessAccountRepository.Search(bySearchTermRequest.SearchTerm, pageIndex, bySearchTermRequest.PageSize);
        var count = businessAccounts.Total;
        
        var result = mapper.Map<List<GetBusinessAccountsBySearchTermResponse>>(businessAccounts.Hits.Select(hit=>hit.Source));
        var response = new PagedResponse<GetBusinessAccountsBySearchTermResponse>(result, (int)count, bySearchTermRequest.PageIndex, bySearchTermRequest.PageSize);
        return response;
    }
}