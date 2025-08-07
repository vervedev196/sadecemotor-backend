using AutoMapper;
using Identity.Data.Relational.ValueObjects;

namespace Identity.API.Features.Reports.GetActivePassiveCountByAccountType;

public class GetActivePassiveCountByAccountTypeResponseMapping : Profile
{
    public GetActivePassiveCountByAccountTypeResponseMapping()
    {
        CreateMap<ActivePassiveAccountCount, GetActivePassiveCountByAccountTypeResponse>()
            .ForMember(dest => dest.AccountType, opt => opt.MapFrom(src => src.AccountType))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Count, opt => opt.MapFrom(src => src.Count));
    }
}