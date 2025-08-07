using AutoMapper;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.Extensions;

namespace Identity.API.Features.Accounts.GetById;

public class GetAccountByIdResponseMapping : Profile
{
    public GetAccountByIdResponseMapping()
    {
        CreateMap<Account, GetAccountByIdResponse>()
            .ForMember(dest => dest.ProfileImageUrl, opt => opt.MapFrom(src => src.ProfileImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ForMember(dest => dest.ProfileCoverImageUrl, opt => opt.MapFrom(src => src.ProfileCoverImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.AccountPackageName, opt => opt.MapFrom(src => string.Join("-", src.AccountPackages.Where(ap=>ap.Status == AccountPackageStatus.Active).Select(ap => ap.Package.Name))))
            .ForMember(dest => dest.StoreLogoUrl, opt => opt.MapFrom(src => src.BusinessAccount.StoreLogoUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.StoreName, opt => opt.MapFrom(src => src.BusinessAccount.StoreName))
            .ForMember(dest => dest.CommercialTitle, opt => opt.MapFrom(src => src.BusinessAccount.CommercialTitle))
            .ForMember(dest => dest.CommunicationPermissionSms, opt => opt.MapFrom(src => src.CommunicationPermissionDate != null))
            .ForMember(dest => dest.CommunicationPermissionEmail, opt => opt.MapFrom(src => src.CommunicationPermissionDate != null))
            .ReverseMap();
    }
}