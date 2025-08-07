using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.Motorcycles.GetById;

public class GetMotorcycleByIdResponseMapping : Profile
{
    public GetMotorcycleByIdResponseMapping()
    {
        CreateMap<Motorcycle, GetMotorcycleByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MotorcycleId))
            .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.Brand))
            .ForMember(dest => dest.BrandModel, opt => opt.MapFrom(src => src.BrandModel))
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => src.MetadataTypeValues.Select(s => new GetMotorcycleByIdResponseMetadata
            {
                MetadataTypeId = s.MetadataTypeId,
                MetadataTypeValueId = s.MetadataValueId ?? Guid.Empty
            })))
            .ReverseMap();
        
        
        CreateMap<Brand, GetMotorcycleByIdResponseBrand>()
            .ForMember(dest => dest.BrandId, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
        
        CreateMap<BrandModel, GetMotorcycleByIdResponseBrandModel>()
            .ForMember(dest => dest.BrandModelId, opt => opt.MapFrom(src => src.BrandModelId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}