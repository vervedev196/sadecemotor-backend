using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Posts.Search;

public class SearchPostResponseMapping : Profile
{
    public SearchPostResponseMapping()
    {
        CreateMap<Post, SearchPostResponse>()
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments))
            .ForMember(dest => dest.ProfilePicture, opt => opt.MapFrom(src => src.ProfilePicture.ToAbsoluteUrl()))
            .ForMember(dest => dest.PostMedia, opt => opt.MapFrom(src => src.PostMedia.Select(media => new PostMedia { Id = media.Id, Url = media.Url.ToAbsoluteUrl() })))
            .ReverseMap();

        CreateMap<Comment, SearchPostResponseComment>()
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments))
            .ForMember(dest => dest.ProfilePicture, opt => opt.MapFrom(src => src.ProfilePicture.ToAbsoluteUrl()))
            .ReverseMap();
    }
}