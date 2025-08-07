using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.DataImports.UploadImages;

public class UploadImagesDataImportRequestHandler(IStorage storage, IMapper mapper) : IRequestHandler<UploadImagesDataImportRequest, Response<UploadImagesDataImportResponse>>
{
    public async Task<Response<UploadImagesDataImportResponse>> Handle(UploadImagesDataImportRequest request, CancellationToken cancellationToken)
    {
            var fileName = Path.GetFileNameWithoutExtension(request.File.FileName);
            var ext = Path.GetExtension(request.File.FileName);
            if (ext is not ".webp")
            {
                throw new DataImportInvalidFileExtensionException(ErrorMessages.InvalidFileExtension);
            }
            var url = await storage.UploadFileAsync("classifieds-service/brand", fileName, request.File);
            if (url == null)
            {
                throw new DataImportMediaUploadFailedException(ErrorMessages.DataImportMediaUploadFailed);
            }
            var result = mapper.Map<UploadImagesDataImportResponse>(url);
            var response = new Response<UploadImagesDataImportResponse>(result);
            return response;
    }
}