using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.GetById;

public class GetMotorcycleMetadataTypeValuesByIdResponseMapping : Profile
{
    public GetMotorcycleMetadataTypeValuesByIdResponseMapping()
    {
        CreateMap<MotorcycleMetadataTypeValue, GetMotorcycleMetadataTypeValuesByIdResponse>()
            .ForMember(dest => dest.Motorcycle, opt => opt.MapFrom(src => src.Motorcycle))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.MetadataType))
            .ForMember(dest => dest.MetadataValue, opt => opt.MapFrom(src => src.MetadataValue))
            .ReverseMap();

        // Metadata
        CreateMap<Motorcycle, GetMotorcycleMetadataTypeValuesByIdResponseMotorcycle>()
            .ReverseMap();

        CreateMap<Brand, GetMotorcycleMetadataTypeValuesByIdResponseBrand>()
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();

        CreateMap<BrandModel, GetMotorcycleMetadataTypeValuesByIdResponseBrandModel>()
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();

        CreateMap<VehicleType, GetMotorcycleMetadataTypeValuesByIdResponseVehicleType>()
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();

        // MetadataType
        CreateMap<MetadataType, GetMotorcycleMetadataTypeValuesByIdResponseMetadataType>()
            .ReverseMap();

        // MetadataValue
        CreateMap<MetadataValue, GetMotorcycleMetadataTypeValuesByIdResponseMetadataValue>()
            .ReverseMap();
    }
}