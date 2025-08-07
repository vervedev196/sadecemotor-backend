using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.Sliders.GetAllSliderByPosition;

public class GetAllSliderByPositionResponseMapping : Profile
{
    public GetAllSliderByPositionResponseMapping()
    {
        CreateMap<Slider, GetAllSliderByPositionResponse>()
            .ForMember(dest => dest.SliderId, opt => opt.MapFrom(src => src.SliderId))
            .ForMember(dest => dest.SliderPosition, opt => opt.MapFrom(src => src.SliderPosition))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.MobileImageUrl, opt => opt.MapFrom(src => src.MobileImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}