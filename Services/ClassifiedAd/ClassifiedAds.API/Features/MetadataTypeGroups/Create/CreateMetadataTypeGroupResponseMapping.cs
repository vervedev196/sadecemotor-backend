using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Create;

public class CreateMetadataTypeGroupResponseMapping : Profile
{
    public CreateMetadataTypeGroupResponseMapping()
    {
        CreateMap<MetadataTypeGroup, CreateMetadataTypeGroupResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataTypeGroupId))
            .ReverseMap();
    }
}