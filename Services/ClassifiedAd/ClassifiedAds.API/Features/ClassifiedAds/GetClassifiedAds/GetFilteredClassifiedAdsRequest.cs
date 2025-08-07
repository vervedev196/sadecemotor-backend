using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds.Models;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetClassifiedAds;

public class GetClassifiedAdsRequest : IRequest<PagedResponse<ClassifiedAdsResponse, FiltersResponse>>
{
    public GetClassifiedAdsFilterModel Filter { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 17;
}

