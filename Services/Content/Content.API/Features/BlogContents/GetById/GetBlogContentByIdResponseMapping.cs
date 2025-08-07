using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.BlogContents.GetById;

public class GetBlogContentByIdResponseMapping : Profile
{
    public GetBlogContentByIdResponseMapping()
    {
        CreateMap<BlogContent, GetBlogContentByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BlogContentId))
            .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(src => src.CoverImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.ThumbnailImageUrl, opt => opt.MapFrom(src => src.ThumbnailImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.BlogCategory))
            .ForMember(dest => dest.PublishedDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();

        CreateMap<Person, GetBlogContentByIdAuthor>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PersonId))
            .ReverseMap();

        CreateMap<BlogCategory, GetBlogContentByIdCategory>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BlogCategoryId))
            .ReverseMap();
    }
}