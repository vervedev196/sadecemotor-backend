using AutoMapper;
using ClassifiedAds.Data.Relational.ValueObjects;

namespace ClassifiedAds.API.Features.Reports.GetCategoryBrandModelLocationClassifiedAdReport;

public class GetCategoryBrandModelLocationClassifiedAdReportResponseMapping : Profile
{
    public GetCategoryBrandModelLocationClassifiedAdReportResponseMapping()
    {
        CreateMap<CategoryBrandModelLocationClassifiedAdGroup, GetCategoryBrandModelLocationClassifiedAdReportResponse>();
    }
}