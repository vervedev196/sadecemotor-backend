using AutoMapper;
using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetById
{
    public class GetOpportunityCategoryCampaignByIdResponseMapping : Profile
    {
        public GetOpportunityCategoryCampaignByIdResponseMapping()
        {
            CreateMap<OpportunityCategoryCampaign, GetOpportunityCategoryCampaignByIdResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.OpportunityCategoryCampaignId))
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.OpportunityCategory.OpportunityCategoryId))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.OpportunityCategory.Name))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company.Name))

                .ForMember(dest => dest.CompanyImageUrl, opt => opt.MapFrom(src =>
                           !string.IsNullOrEmpty(src.Company.ImageUrl) ? src.Company.ImageUrl.ToAbsoluteUrl() : src.Company.ImageUrl))

                .ForMember(dest => dest.CompanyIconUrl, opt => opt.MapFrom(src =>
                           !string.IsNullOrEmpty(src.OpportunityCategory.IconUrl) ? src.OpportunityCategory.IconUrl.ToAbsoluteUrl() : src.OpportunityCategory.IconUrl))

                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.ImageUrl) ? src.ImageUrl.ToAbsoluteUrl() : src.ImageUrl))

                .ReverseMap();
        }
    }
}
