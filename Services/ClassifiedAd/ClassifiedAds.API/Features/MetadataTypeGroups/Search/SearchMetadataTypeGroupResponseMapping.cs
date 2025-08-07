using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Search;

public class SearchMetadataTypeGroupResponseMapping : Profile
{
    public SearchMetadataTypeGroupResponseMapping()
    {
        CreateMap<MetadataTypeGroup, SearchMetadataTypeGroupResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataTypeGroupId))
            .ReverseMap();
    }
}