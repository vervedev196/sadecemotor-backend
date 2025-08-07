using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.BlogContents.GetAll;

public class GetAllBlogContentsResponseMapping : Profile
{
    public GetAllBlogContentsResponseMapping()
    {
        CreateMap<BlogContent, GetAllBlogContentsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BlogContentId))
            .ForMember(dest => dest.ThumbnailImageUrl, opt => opt.MapFrom(src => src.ThumbnailImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.PublishedDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ForMember(dest => dest.ViewCount, opt => opt.MapFrom(src => src.ViewCount))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.BlogCategory))
            .ReverseMap();

        CreateMap<Person, GetAllBlogContentsAuthor>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PersonId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
        
        CreateMap<BlogCategory, GetAllBlogContentsCategory>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BlogCategoryId))
            .ReverseMap();
    }
}