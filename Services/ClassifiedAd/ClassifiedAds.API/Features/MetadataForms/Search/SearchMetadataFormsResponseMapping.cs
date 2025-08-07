using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataForms.Search;

public class SearchMetadataFormsResponseMapping : Profile
{
    public SearchMetadataFormsResponseMapping()
    {
        CreateMap<MetadataForm, SearchMetadataFormsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataFormId))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.ParentCategoryId, opt => opt.MapFrom(src => src.Category.ParentCategoryId))
            .ForMember(dest => dest.MetadataTypeName, opt => opt.MapFrom(src => src.MetadataType.Name))
            .ReverseMap();
    }
}