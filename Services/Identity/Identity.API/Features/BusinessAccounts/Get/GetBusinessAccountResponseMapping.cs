using AutoMapper;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.Extensions;

namespace Identity.API.Features.BusinessAccounts.Get;

public class GetBusinessAccountResponseMapping : Profile
{
    public GetBusinessAccountResponseMapping()
    {
        CreateMap<BusinessAccount, GetBusinessAccountResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BusinessAccountId))
            .ForMember(dest => dest.StoreLogoUrl, opt => opt.MapFrom(src => src.StoreLogoUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.AccountPackageName, opt => opt.MapFrom(src => string.Join("-", src.Account.AccountPackages.Where(ap => ap.Status == AccountPackageStatus.Active).Select(ap => ap.Package.Name))))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Account.Gender))
            .ForMember(dest => dest.BusinessAccountStatus, opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.AccountType, opt => opt.MapFrom(src => src.Account.AccountType))
            .ReverseMap();
    }
}