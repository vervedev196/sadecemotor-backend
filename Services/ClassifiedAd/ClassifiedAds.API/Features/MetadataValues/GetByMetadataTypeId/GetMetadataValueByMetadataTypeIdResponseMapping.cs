using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataValues.GetByMetadataTypeId;

public class GetMetadataValueByMetadataTypeIdResponseMapping : Profile
{
    public GetMetadataValueByMetadataTypeIdResponseMapping()
    {
        CreateMap<MetadataValue, GetMetadataValueByMetadataTypeIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataValueId))
            .ReverseMap();
    }
}