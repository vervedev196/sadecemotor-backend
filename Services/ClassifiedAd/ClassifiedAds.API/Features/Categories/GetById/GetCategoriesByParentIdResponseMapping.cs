using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.Categories.GetById;

public class GetCategoriesByParentIdResponseMapping : Profile
{
    public GetCategoriesByParentIdResponseMapping()
    {
        CreateMap<Category, GetCategoriesByParentIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CategoryId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.HasChild, opt => opt.MapFrom(src => src.ChildCategories.Any()))
            .ReverseMap();
    }
}