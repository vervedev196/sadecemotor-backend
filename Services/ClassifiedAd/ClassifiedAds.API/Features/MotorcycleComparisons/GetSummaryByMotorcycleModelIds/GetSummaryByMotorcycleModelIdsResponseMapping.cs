using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetSummaryByMotorcycleModelIds;

public class GetSummaryByMotorcycleModelIdsResponseMapping : Profile
{
    public GetSummaryByMotorcycleModelIdsResponseMapping()
    {
        CreateMap<Motorcycle, GetSummaryByMotorcyclesResponse>()
            .ForMember(dest => dest.MotorcycleId, opt => opt.MapFrom(src => src.MotorcycleId))
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.Name))
            .ForMember(dest => dest.BrandImageUrl, opt => opt.MapFrom(src => src.Brand.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.ModelName, opt => opt.MapFrom(src => src.BrandModel.Name))
            .ForMember(dest => dest.BrandModelId, opt => opt.MapFrom(src => src.BrandModel.BrandModelId))
            .ForMember(dest => dest.VehicleTypeName, opt => opt.MapFrom(src => src.BrandModel.VehicleType.Name))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.BrandModel.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}