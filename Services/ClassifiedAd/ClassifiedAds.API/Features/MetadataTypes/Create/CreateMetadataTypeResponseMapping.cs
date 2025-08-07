using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataTypes.Create;

public class CreateMetadataTypeResponseMapping : Profile
{
    public CreateMetadataTypeResponseMapping()
    {
        CreateMap<MetadataType, CreateMetadataTypeResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataTypeId))
            .ReverseMap();
    }
}