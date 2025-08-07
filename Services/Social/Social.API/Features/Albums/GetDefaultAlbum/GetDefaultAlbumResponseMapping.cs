using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Albums.GetDefaultAlbum;

public class GetDefaultAlbumResponseMapping : Profile
{
    public GetDefaultAlbumResponseMapping()
    {
        CreateMap<Album, GetDefaultAlbumResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AlbumId))
            .ForMember(dest => dest.TotalImages, opt => opt.MapFrom(src => src.Images.Count))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();
        
        CreateMap<AlbumImage, GetDefaultAlbumResponseImage>()
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}