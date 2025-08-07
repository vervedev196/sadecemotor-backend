using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.ClassifiedAdFilters.GetAll;

public class GetClassifiedAdFiltersByTypeResponseMapping : Profile
{
    public GetClassifiedAdFiltersByTypeResponseMapping()
    {
        CreateMap<ClassifiedAdFilter, GetClassifiedAdFiltersByTypeResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdFilterId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Query, opt => opt.MapFrom(src => src.Query))
            .ReverseMap();

        CreateMap<ClassifiedAdFilterQuery, GetClassifiedAdFiltersQuery>()
            .ReverseMap();
    }
}