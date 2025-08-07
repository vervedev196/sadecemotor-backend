using AutoMapper;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.API.Constants;

namespace ClassifiedAds.API.Features.External.GetClassifiedAds
{
    public class ExternalGetClassifiedAdsRequestHandler(IElasticClassifiedAdRepository elasticClassifiedAdRepository, IMapper mapper) : 
        IRequestHandler<ExternalGetClassifiedAdsRequest, PagedResponse<ExternalGetClassifiedAdsResponse>>
    {
        public async Task<PagedResponse<ExternalGetClassifiedAdsResponse>> Handle(ExternalGetClassifiedAdsRequest request, CancellationToken cancellationToken)
        {
            var customer = await IdentityGrpcClient.GetAccountsSummaryByEmail(request.Email);

            if(customer == null)
            {
                throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
            }

            var pageIndex = request.PageIndex - 1;

            var search = await elasticClassifiedAdRepository.Search(
                request.SearchTerm, request.CategoryId, request.CategoryType, request.BrandId, 
                request.ModelId, request.CityId, request.TownId, request.ClassifiedAdStatus, 
                request.StartDate, request.EndDate, null, [Guid.Parse(customer.AccountId)], pageIndex, request.PageSize, cancellationToken);

            var classifiedAds = search.Hits.Select(hit => hit.Source);

            var result = mapper.Map<List<ExternalGetClassifiedAdsResponse>>(classifiedAds);

            foreach (var classifiedAd in result)
            {
                classifiedAd.Account = new ExternalGetClassifiedAdsResponseAccount() 
                {
                    AccountId = Guid.Parse(customer.AccountId),
                    FirstName = customer.FirstName, 
                    LastName = customer.LastName 
                };
            }

            var response = new PagedResponse<ExternalGetClassifiedAdsResponse>(result, (int)search.Total, request.PageIndex, request.PageSize);

            return response;
        }
    }
}
