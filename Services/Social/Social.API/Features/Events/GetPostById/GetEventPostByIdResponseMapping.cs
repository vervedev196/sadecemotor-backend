using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.GetPostById;

public class GetEventPostByIdResponseMapping : Profile
{
    public GetEventPostByIdResponseMapping()
    {
        CreateMap<EventPost, GetEventPostByIdResponse>()
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments))
            .ForMember(dest => dest.ProfilePicture, opt => opt.MapFrom(src => src.ProfilePicture.ToAbsoluteUrl()))
            .ForMember(dest => dest.PostMedias, opt => opt.MapFrom(src => src.PostMedias.Select(media => new PostMedia { Id = media.Id, Url = media.Url.ToAbsoluteUrl() })))
            .ReverseMap();

        CreateMap<Comment, GetEventPostByIdResponseComment>()
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments))
            .ForMember(dest => dest.ProfilePicture, opt => opt.MapFrom(src => src.ProfilePicture.ToAbsoluteUrl()))
            .ReverseMap();
    }
}