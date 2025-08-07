using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Albums.GetDefaultAlbumByAccountId;

public class GetDefaultAlbumByAccountIdResponseMapping : Profile
{
    public GetDefaultAlbumByAccountIdResponseMapping()
    {
        CreateMap<Album, GetDefaultAlbumByAccountIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AlbumId))
            .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images))
            .ReverseMap();

        CreateMap<AlbumImage, GetDefaultAlbumByAccountIdImage>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AlbumImageId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}