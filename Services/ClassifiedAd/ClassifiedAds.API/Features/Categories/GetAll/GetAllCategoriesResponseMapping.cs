using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.Categories.GetAll;

public class GetAllCategoriesResponseMapping : Profile
{
    public GetAllCategoriesResponseMapping()
    {
        CreateMap<Category, GetAllCategoriesResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CategoryId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.HasChild, opt => opt.MapFrom(src => src.ChildCategories.Any()))
            .ReverseMap();
    }
}