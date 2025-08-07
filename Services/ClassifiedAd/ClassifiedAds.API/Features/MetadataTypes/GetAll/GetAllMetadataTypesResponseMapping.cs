using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataTypes.GetAll;

public class GetAllMetadataTypesResponseMapping : Profile
{
    public GetAllMetadataTypesResponseMapping()
    {
        CreateMap<MetadataType, GetAllMetadataTypesResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataTypeId))
            .ForMember(dest => dest.GroupName, opt => opt.MapFrom(src => src.MetadataTypeGroup.Name))
            .ForMember(dest => dest.HasValues, opt => opt.MapFrom(src => src.MetadataValues.Count > 0))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ReverseMap();
    }
}