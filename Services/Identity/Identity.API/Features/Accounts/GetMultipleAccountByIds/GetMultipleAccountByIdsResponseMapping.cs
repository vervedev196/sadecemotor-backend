using AutoMapper;
using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace Identity.API.Features.Accounts.GetMultipleAccountByIds;

public class GetMultipleAccountByIdsResponseMapping : Profile
{
    public GetMultipleAccountByIdsResponseMapping()
    {
        CreateMap<Account, GetMultipleAccountByIdsResponse>()
            .ForMember(dest => dest.AccountId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.ProfileImageUrl, opt => opt.MapFrom(src => src.ProfileImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ForMember(dest => dest.ProfileCoverImageUrl, opt => opt.MapFrom(src => src.ProfileCoverImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.StoreLogoUrl, opt => opt.MapFrom(src => src.BusinessAccount.StoreLogoUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.StoreName, opt => opt.MapFrom(src => src.BusinessAccount.StoreName))
            .ForMember(dest => dest.CommercialTitle, opt => opt.MapFrom(src => src.BusinessAccount.CommercialTitle))
            .ReverseMap();
    }
}