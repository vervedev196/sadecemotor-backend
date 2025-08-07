using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Albums.GetAll;

public class GetAllAlbumsResponseMapping : Profile
{
    public GetAllAlbumsResponseMapping()
    {
        CreateMap<Album, GetAllAlbumsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AlbumId))
            .ForMember(dest => dest.TotalImages, opt => opt.MapFrom(src => src.Images.Count))
            .ForMember(dest => dest.CoverUrl, opt => opt.MapFrom(src => src.Images.OrderBy(p => p.AlbumImageId).Select(p => p.ImageUrl.ToAbsoluteUrl()).FirstOrDefault()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();
    }
}