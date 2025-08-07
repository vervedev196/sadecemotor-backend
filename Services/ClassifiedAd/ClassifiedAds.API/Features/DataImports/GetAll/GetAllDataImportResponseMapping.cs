using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.DataImports.GetAll;

public class GetAllDataImportResponseMapping : Profile
{
    public GetAllDataImportResponseMapping()
    {
        CreateMap<DataImport, GetAllDataImportResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.FileUrl, opt => opt.MapFrom(src => src.FileUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}