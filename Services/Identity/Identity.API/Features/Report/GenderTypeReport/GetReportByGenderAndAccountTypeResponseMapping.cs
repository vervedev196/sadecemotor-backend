using AutoMapper;
using Identity.Data.Relational.ValueObjects;

namespace Identity.API.Features.Report.GenderTypeReport;

public class GetReportByGenderAndAccountTypeResponseMapping : Profile
{
    public GetReportByGenderAndAccountTypeResponseMapping()
    {
        CreateMap<CountByGenderAndAccountType, GetReportByGenderAndAccountTypeResponse>().ReverseMap();
    }
}