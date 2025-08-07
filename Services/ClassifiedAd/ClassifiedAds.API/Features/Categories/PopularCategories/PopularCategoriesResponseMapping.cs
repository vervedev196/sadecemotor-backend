using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.Categories.PopularCategories;

public class PopularCategoriesResponseMapping : Profile
{
    public PopularCategoriesResponseMapping()
    {
        CreateMap<Category, PopularCategoriesResponse>()
            .ForMember(x => x.CategoryId, opt => opt.MapFrom(x => x.CategoryId))
            .ForMember(x => x.Name, opt => opt.MapFrom(x => x.Name))
            .ForMember(x => x.ImageUrl, opt => opt.MapFrom(x => x.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}