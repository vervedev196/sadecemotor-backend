using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.BlogContents.Create;

public class CreateBlogContentResponseMapping : Profile
{
    public CreateBlogContentResponseMapping()
    {
        CreateMap<BlogContent, CreateBlogContentResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BlogContentId))
            .ReverseMap();
    }
}