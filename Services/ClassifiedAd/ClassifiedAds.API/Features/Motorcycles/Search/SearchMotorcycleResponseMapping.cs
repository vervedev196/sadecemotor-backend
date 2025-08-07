using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.Motorcycles.Search;

public class SearchMotorcycleResponseMapping : Profile
{
    public SearchMotorcycleResponseMapping()
    {
        CreateMap<Motorcycle, SearchMotorcycleResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MotorcycleId))
            .ForMember(dest => dest.BrandId, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.BrandModelName, opt => opt.MapFrom(src => src.BrandModel.Name))
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.Name))
            .ForMember(dest => dest.BrandModelId, opt => opt.MapFrom(src => src.BrandModelId)).ReverseMap();
    }
}