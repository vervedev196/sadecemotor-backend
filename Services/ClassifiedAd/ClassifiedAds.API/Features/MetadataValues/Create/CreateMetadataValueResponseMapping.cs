using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataValues.Create;

public class CreateMetadataValueResponseMapping : Profile
{
    public CreateMetadataValueResponseMapping()
    {
        CreateMap<MetadataValue, CreateMetadataValueResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataValueId))
            .ReverseMap();

    }
}