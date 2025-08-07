using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.BlogCategories.GetAll;

public class GetAllBlogCategoriesResponseMapping : Profile
{
    public GetAllBlogCategoriesResponseMapping()
    {
        CreateMap<BlogCategory, GetAllBlogCategoriesResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BlogCategoryId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}