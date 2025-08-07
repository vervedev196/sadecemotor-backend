using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAdList;

public class GetAccountClassifiedAdListRequestHandler(IClassifiedAdRepository classifiedAdRepository, IMapper mapper) : IRequestHandler<GetAccountClassifiedAdListRequest, PagedResponse<GetAccountClassifiedAdListResponse>>
{
    public Task<PagedResponse<GetAccountClassifiedAdListResponse>> Handle(GetAccountClassifiedAdListRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var getClassifiedAdByCustomerIdSpecification = new GetClassifiedAdByCustomerIdSpecification(request.AccountId, pageIndex, request.PageSize, "Category", "Town", "Brand", "City", "Media", "AdAcceleratePackages");
        var classifiedAds = classifiedAdRepository.GetAll(getClassifiedAdByCustomerIdSpecification);
        var count = classifiedAdRepository.Count(getClassifiedAdByCustomerIdSpecification);

        var result = mapper.Map<List<GetAccountClassifiedAdListResponse>>(classifiedAds);
        foreach (var data in result)
        {
            data.PublicationDate = data.UnPublishDate ?? data.PublicationDate;
        }
        var response = new PagedResponse<GetAccountClassifiedAdListResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}