using AutoMapper;
using Identity.Data.Relational.ValueObjects;

namespace Identity.API.Features.Reports.GetAcceleratePackageCountByAccountType;

public class GetAcceleratePackageCountByAccountTypeResponseMapping : Profile
{
    public GetAcceleratePackageCountByAccountTypeResponseMapping()
    {
        CreateMap<AccountTypeCount, GetAcceleratePackageCountByAccountTypeResponse>()
            .ForMember(dest => dest.AccountType, opt => opt.MapFrom(src => src.AccountType))
            .ForMember(dest => dest.Count, opt => opt.MapFrom(src => src.Count));
    }
}