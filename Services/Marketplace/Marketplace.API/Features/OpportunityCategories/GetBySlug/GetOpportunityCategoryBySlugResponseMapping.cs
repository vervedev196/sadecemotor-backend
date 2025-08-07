using AutoMapper;
using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace Marketplace.API.Features.OpportunityCategories.GetBySlug
{
    public class GetOpportunityCategoryBySlugResponseMapping : Profile
    {
        public GetOpportunityCategoryBySlugResponseMapping()
        {
            CreateMap<OpportunityCategory, GetOpportunityCategoryBySlugResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.OpportunityCategoryId))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.ImageUrl) ? src.ImageUrl.ToAbsoluteUrl() : src.ImageUrl))
                .ForMember(dest => dest.MobileImageUrl, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.MobileImageUrl) ? src.MobileImageUrl.ToAbsoluteUrl() : src.MobileImageUrl))
                .ForMember(dest => dest.IconUrl, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.IconUrl) ? src.IconUrl.ToAbsoluteUrl() : src.IconUrl))
                .ForMember(dest => dest.IsComingSoon, opt => opt.MapFrom(src => 
                          (src.OpportunityCategoryCampaigns != null && src.OpportunityCategoryCampaigns.Any()) ? false : src.IsComingSoon))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.CategoryType));
        }
    }
}
