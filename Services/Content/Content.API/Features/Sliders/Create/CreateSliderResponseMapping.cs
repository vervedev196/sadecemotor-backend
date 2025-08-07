using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.Sliders.Create;

public class CreateSliderResponseMapping : Profile
{
    public CreateSliderResponseMapping()
    {
        CreateMap<Slider, CreateSliderResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.SliderId))
            .ReverseMap();
    }
}