using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.Motorcycles.Create;

public class CreateMotorcycleResponseMapping : Profile
{
    public CreateMotorcycleResponseMapping()
    {
        CreateMap<Motorcycle, CreateMotorcycleResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MotorcycleId))
            .ForMember(dest => dest.BrandId, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.BrandModelId, opt => opt.MapFrom(src => src.BrandModelId)).ReverseMap();
    }
}