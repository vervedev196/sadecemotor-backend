using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAdList;

public class GetAccountClassifiedAdListResponseMapping : Profile
{
    public GetAccountClassifiedAdListResponseMapping()
    {
        CreateMap<ClassifiedAd, GetAccountClassifiedAdListResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.ClassifiedAdNumber, opt => opt.MapFrom(src => src.ClassifiedAdNumber))
            .ForMember(dest => dest.PublicationDate, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.Name))
            .ForMember(dest => dest.TownName, opt => opt.MapFrom(src => src.Town.Name))
            .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City.Name))
            .ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(src => src.AdAcceleratePackages.Count > 0))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.RemainingDayCount, opt => opt.MapFrom(src => src.PublicationEndDate != null ? (src.PublicationEndDate - DateTime.UtcNow).Value.Days : null as int?))
            .ForMember(dest => dest.AcceleratePakcages, opt => opt.MapFrom(src => src.AdAcceleratePackages))
            .ForMember(dest => dest.ImageUrl, opt =>
                {
                    opt.Condition(src => src.Media.Any(m => m.IsCover));
                    opt.MapFrom(src => src.Media.FirstOrDefault(f => f.IsCover).Url.ToAbsoluteUrl());
                }
            )
            .ReverseMap();

        CreateMap<ClassifiedAdAcceleratePackage, GetAccountClassifiedAdListResponseAcceleratePackage>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AcceleratePackagePriceId))
            .ReverseMap();
    }
}