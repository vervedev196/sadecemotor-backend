using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataValues.GetById;

public class GetMetadataValueByIdResponseMapping : Profile
{
    public GetMetadataValueByIdResponseMapping()
    {
        CreateMap<MetadataValue, GetMetadataValueByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataValueId))
            .ReverseMap();
    }
}