using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.BlogCategories.Create;

public class CreateBlogCategoryResponseMapping : Profile
{
    public CreateBlogCategoryResponseMapping()
    {
        CreateMap<BlogCategory, CreateBlogCategoryResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BlogCategoryId))
            .ReverseMap();
    }
}