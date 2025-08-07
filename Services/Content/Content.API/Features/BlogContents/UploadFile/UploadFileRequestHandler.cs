using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Resolvers;

namespace Content.API.Features.BlogContents.UploadFile;

public class UploadFileRequestHandler(IStorage storage) : IRequestHandler<UploadFileRequest, Response<UploadFileResponse>>
{
    public async Task<Response<UploadFileResponse>> Handle(UploadFileRequest request, CancellationToken cancellationToken)
    {
        var fileName = Path.GetExtension(request.File.FileName) != ".gif" ? $"{Guid.NewGuid()}.webp" : $"{Guid.NewGuid()}.gif";
        var bytes = await request.File.FileGetByte();
        var image = SkiaSharpImageResizer.Resize(bytes);
        var url = await storage.UploadFileAsync("blog/assets", fileName, request.File.ContentType, image.FileContents);
        var response = new Response<UploadFileResponse>(new UploadFileResponse { Url = url, CdnUrl = url.ToAbsoluteUrl() });
        return response;
    }
}