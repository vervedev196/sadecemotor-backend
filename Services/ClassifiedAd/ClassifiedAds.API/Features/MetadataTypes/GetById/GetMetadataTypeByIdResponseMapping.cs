using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataTypes.GetById;

public class GetMetadataTypeByIdResponseMapping : Profile
{
    public GetMetadataTypeByIdResponseMapping()
    {
        CreateMap<MetadataType, GetMetadataTypeByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataTypeId))
            .ForMember(dest => dest.Values, opt => opt.MapFrom(src => src.MetadataValues))
            .ReverseMap();

        CreateMap<MetadataValue, GetMetadataTypeByIdValue>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataValueId))
            .ReverseMap();
    }
}