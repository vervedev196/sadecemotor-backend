using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.DataImports.Create;

public class CreateDataImportResponseMapping : Profile
{
    public CreateDataImportResponseMapping()
    {
        CreateMap<DataImport, CreateDataImportResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.FileUrl, opt => opt.MapFrom(src => src.FileUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}