using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Albums.GetById;

public class GetAllAlbumsResponseMapping : Profile
{
    public GetAllAlbumsResponseMapping()
    {
        CreateMap<Album, GetAlbumByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AlbumId))
            .ForMember(dest => dest.TotalImages, opt => opt.MapFrom(src => src.Images.Count))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();

        CreateMap<AlbumImage, GetAlbumByIdResponseImage>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AlbumImageId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}