using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Discovers.GetAll;

public class GetAllDiscoversResponseMapping : Profile
{
    public GetAllDiscoversResponseMapping()
    {
        CreateMap<Post, GetAllDiscoversResponseSocial>()
            .ForMember(dest => dest.ProfilePicture, opt => opt.MapFrom(src => src.ProfilePicture.ToAbsoluteUrl()))
            .ForMember(dest => dest.PostMedia, opt => opt.MapFrom(src => src.PostMedia.Select(media => new PostMedia { Id = media.Id, Url = media.Url.ToAbsoluteUrl() })))
            .ReverseMap();
    }
}