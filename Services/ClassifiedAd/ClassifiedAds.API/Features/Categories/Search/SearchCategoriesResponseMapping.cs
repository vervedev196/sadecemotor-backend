using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.Categories.Search;

public class SearchCategoriesResponseMapping : Profile
{
    public SearchCategoriesResponseMapping()
    {
        CreateMap<Category, SearchCategoriesResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CategoryId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Order, opt => opt.MapFrom(src => src.Order))
            .ReverseMap();
    }
}