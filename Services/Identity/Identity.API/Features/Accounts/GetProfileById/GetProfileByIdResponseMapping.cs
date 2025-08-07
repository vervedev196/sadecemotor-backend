using AutoMapper;
using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace Identity.API.Features.Accounts.GetProfileById;

public class GetProfileByIdResponseMapping : Profile
{
    public GetProfileByIdResponseMapping()
    {
        CreateMap<Account, GetProfileByIdResponse>()
            .ForMember(dest => dest.ProfileImageUrl, opt => opt.MapFrom(src => src.ProfileImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.ProfileCoverImageUrl, opt => opt.MapFrom(src => src.ProfileCoverImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ForMember(dest => dest.CommercialTitle, opt => opt.MapFrom(src => src.BusinessAccount.CommercialTitle))
            .ForMember(dest => dest.StoreName, opt => opt.MapFrom(src => src.BusinessAccount.StoreName))
            .ForMember(dest => dest.StoreLogoUrl, opt => opt.MapFrom(src => src.BusinessAccount.StoreLogoUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}