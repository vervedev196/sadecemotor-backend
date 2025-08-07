using AutoMapper;
using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace Marketplace.API.Features.OpportunityCategories.Create
{
    public class CreateOpportunityCategoryResponseMapping : Profile
    {
        public CreateOpportunityCategoryResponseMapping()
        {
            CreateMap<OpportunityCategory, CreateOpportunityCategoryResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.OpportunityCategoryId))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
                .ForMember(dest => dest.MobileImageUrl, opt => opt.MapFrom(src => src.MobileImageUrl.ToAbsoluteUrl()))
                .ForMember(dest => dest.IconUrl, opt => opt.MapFrom(src => src.IconUrl.ToAbsoluteUrl()))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.CategoryType));
        }
    }
}
