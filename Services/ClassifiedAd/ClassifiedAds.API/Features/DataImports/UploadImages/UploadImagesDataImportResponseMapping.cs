using AutoMapper;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.DataImports.UploadImages;

public class UploadImagesDataImportResponseMapping: Profile
{
    public UploadImagesDataImportResponseMapping()
    {
        CreateMap<string, UploadImagesDataImportResponse>()
            .ForMember(dest => dest.FileUrl, opt => opt.MapFrom(src => src.ToAbsoluteUrl()))
            .ReverseMap();
    }
}