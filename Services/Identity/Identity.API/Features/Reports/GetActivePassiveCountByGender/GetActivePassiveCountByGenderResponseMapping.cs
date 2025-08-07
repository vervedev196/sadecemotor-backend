using AutoMapper;
using Identity.Data.Relational.ValueObjects;

namespace Identity.API.Features.Reports.GetActivePassiveCountByGender;

public class GetActivePassiveCountByGenderResponseMapping : Profile
{
    public GetActivePassiveCountByGenderResponseMapping()
    {
        CreateMap<ActivePassiveAccountGenderCount, GetActivePassiveCountByGenderResponse>().ReverseMap();
    }
}