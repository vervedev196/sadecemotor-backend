using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.BlogContents.Search;

public class SearchBlogContentResponseMapping : Profile
{
    public SearchBlogContentResponseMapping()
    {
        CreateMap<BlogContent, SearchBlogContentResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BlogContentId))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.ContentStatus))
            .ForMember(dest => dest.PublicationDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ForMember(dest => dest.BlogCategory, opt => opt.MapFrom(src =>
                new SearchBlogContentResponseBlogCategory()
                {
                    Id = src.BlogCategory.BlogCategoryId,
                    Name = src.BlogCategory.Name
                }))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src =>
                new SearchBlogContentResponseAuthor()
                {
                    Id = src.Author.PersonId,
                    FirstName = src.Author.Name,
                    LastName = src.Author.Surname,
                    Title = src.Author.Title
                }))
            .ReverseMap();
    }
}