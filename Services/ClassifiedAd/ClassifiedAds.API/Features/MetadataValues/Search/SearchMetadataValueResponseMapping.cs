using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataValues.Search;

public class SearchMetadataValueResponseMapping : Profile
{
    public SearchMetadataValueResponseMapping()
    {
        CreateMap<MetadataValue, SearchMetadataValueResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataValueId))
            .ForMember(dest => dest.Order, opt => opt.MapFrom(src => src.Order))
            .ReverseMap();
    }
}