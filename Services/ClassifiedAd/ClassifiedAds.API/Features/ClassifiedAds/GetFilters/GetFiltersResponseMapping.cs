using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetFilters;

public class GetFiltersResponseMapping : Profile
{
    public GetFiltersResponseMapping()
    {
        CreateMap<MetadataForm, GetFiltersResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataFormId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.MetadataType.Name))
            .ForMember(dest => dest.Values, opt => opt.MapFrom(src => src.MetadataType.MetadataValues))
            .ReverseMap();
        
        
        CreateMap<MetadataValue, GetFiltersValue>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataValueId))
            .ReverseMap();
        
    }
}