using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.BlogContents.Get;

public class GetContentResponseMapping : Profile
{
    public GetContentResponseMapping()
    {
        CreateMap<BlogContent, GetContentResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BlogContentId))
            .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(src => src.CoverImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.BlogCategory))
            .ForMember(dest => dest.PublishedDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();

        CreateMap<Person, GetContentAuthor>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PersonId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
        
        CreateMap<BlogCategory, GetContentCategory>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BlogCategoryId))
            .ReverseMap();
    }
}