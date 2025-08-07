using MediatR;
using SadeceMotor.Shared.Models;
namespace ClassifiedAds.API.Features.DataImports.UploadImages;

public class UploadImagesDataImportRequest : IRequest<Response<UploadImagesDataImportResponse>>
{
    public IFormFile File { get; set; }
}