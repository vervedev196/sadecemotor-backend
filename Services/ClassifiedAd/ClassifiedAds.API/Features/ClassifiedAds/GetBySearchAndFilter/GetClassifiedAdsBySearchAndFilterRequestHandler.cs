using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using MediatR;
using Microsoft.IdentityModel.Tokens;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Protos;
using SadeceMotor.Shared.Services;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetBySearchAndFilter;

public class GetClassifiedAdsBySearchAndFilterRequestHandler(IElasticClassifiedAdRepository elasticClassifiedAdRepository, IMapper mapper) : IRequestHandler<GetClassifiedAdsBySearchAndFilterRequest, PagedResponse<GetClassifiedAdsBySearchAndFilterResponse>>
{
    public async Task<PagedResponse<GetClassifiedAdsBySearchAndFilterResponse>> Handle(GetClassifiedAdsBySearchAndFilterRequest request, CancellationToken cancellationToken)
    {
        List<MultipleAccountByIds>? searchAccounts = null;

        if (!request.SearchTerm.IsNullOrEmpty())
        {
            var searchResponse = await IdentityGrpcClient.GetAccountsBySearch(request.SearchTerm,cancellationToken);
            if (searchResponse is { Accounts.Count: > 0 })
            {
                searchAccounts = searchResponse.Accounts.ToList();
                request.SearchTerm = null;
            }
        }

        var accountIds = searchAccounts?.Select(a => Guid.TryParse(a.AccountId, out var id) ? id : Guid.Empty).ToList();
        
        var pageIndex = request.PageIndex - 1;
        var search = await elasticClassifiedAdRepository.Search(request.SearchTerm, request.CategoryId, request.CategoryType, request.BrandId, request.ModelId, 
            request.CityId, request.TownId, request.ClassifiedAdStatus, request.StartDate, request.EndDate, request.AcceleratePlaces, accountIds
            , pageIndex, request.PageSize, cancellationToken);

        var classifiedAds = search.Hits.Select(hit => hit.Source);

        var result = mapper.Map<List<GetClassifiedAdsBySearchAndFilterResponse>>(classifiedAds);

        if (searchAccounts != null)
        {
            foreach (var classifiedAd in result)
            {
                var account = searchAccounts?.Find(a => a.AccountId == classifiedAd.AccountId.ToString());
                if (account == null)
                {
                    // throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
                    continue;
                }

                classifiedAd.Account = new GetClassifiedAdsBySearchAndFilterResponseAccount() { AccountId = Guid.Parse(account.AccountId), UserName = account.UserName , Email = account.Email, FirstName = account.FirstName, LastName = account.LastName };
            }
        }

        var response = new PagedResponse<GetClassifiedAdsBySearchAndFilterResponse>(result, (int)search.Total, request.PageIndex, request.PageSize);

        return response;
    }
}