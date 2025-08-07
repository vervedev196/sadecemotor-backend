using AutoMapper;
using ClassifiedAds.Data.ElasticSearch.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.External.GetClassifiedAds
{
    public class ExternalGetClassifiedAdsResponseMapping : Profile
    {
        public ExternalGetClassifiedAdsResponseMapping()
        {
            CreateMap<ClassifiedAd, ExternalGetClassifiedAdsResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.AccountId, opt => opt.MapFrom(src => src.CustomerId))
                .ForMember(dest => dest.ClassifiedAdNumber, opt => opt.MapFrom(src => src.ClassifiedAdNumber))
                .ForMember(dest => dest.PublicationEndDate, opt => opt.MapFrom(src => src.PublicationEndDate))
                .ForMember(dest => dest.ApprovalDate, opt => opt.MapFrom(src => src.ApprovedAt))
                .ForMember(dest => dest.CreateDate, opt => opt.MapFrom(src => src.CreatedUtc))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.Name))
                .ForMember(dest => dest.TownName, opt => opt.MapFrom(src => src.Town.Name))
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City.Name))
                .ForMember(dest => dest.RemainingDay, opt => opt.MapFrom(src => src.PublicationEndDate != null ? (src.PublicationEndDate - DateTime.UtcNow).Value.Days : 0))
                .ForMember(dest => dest.ImageUrl, opt =>
                {
                    opt.Condition(src => src.Media.Any(m => m.IsCover));
                    opt.MapFrom(src => src.Media.FirstOrDefault(f => f.IsCover).Url.ToAbsoluteUrl());
                }
                )
                .ReverseMap();
        }
    }
}
