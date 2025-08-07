using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.DataImports.GetById;

public class GetDataImportByIdResponseMapping : Profile
{
    public GetDataImportByIdResponseMapping()
    {
        CreateMap<DataImport, GetDataImportByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ReverseMap();
    }
}