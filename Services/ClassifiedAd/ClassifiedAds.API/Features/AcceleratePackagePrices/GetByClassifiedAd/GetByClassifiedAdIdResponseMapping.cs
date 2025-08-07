using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.GetByClassifiedAd;

public class GetByClassifiedAdIdResponseMapping : Profile
{
    public GetByClassifiedAdIdResponseMapping()
    {
        CreateMap<AcceleratePackagePrice, GetByClassifiedAdIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AcceleratePackagePriceId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.AcceleratePackage.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.AcceleratePackage.Description))
            .ForMember(dest => dest.IsPopular, opt => opt.MapFrom(src => src.AcceleratePackage.IsPopular))
            .ForMember(dest => dest.Features, opt => opt.MapFrom(src => src.AcceleratePackage.Features))
            .ForMember(dest => dest.AcceleratePlace, opt => opt.MapFrom(src => src.AcceleratePackage.AcceleratePlace))
            .ForMember(dest => dest.MonthlyPrice, opt => opt.MapFrom(src => src.MonthPrice))
            .ForMember(dest => dest.WeeklyPrice, opt => opt.MapFrom(src => src.WeekPrice))
            .ForMember(dest => dest.Required, opt => opt.MapFrom(src => src.AcceleratePackage.Required))
            .ReverseMap();
    }
}