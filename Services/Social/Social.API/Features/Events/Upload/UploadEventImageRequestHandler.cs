using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Resolvers;

namespace Social.API.Features.Events.Upload;

public class UploadEventImageRequestHandler(IStorage storage) : IRequestHandler<UploadEventImageRequest, Response<UploadEventImageResponse>>
{
    public async Task<Response<UploadEventImageResponse>> Handle(UploadEventImageRequest request, CancellationToken cancellationToken)
    {
        var fileName = $"{Guid.NewGuid()}.webp";
        var buffer = await request.File.FileGetByte();
        var file = SkiaSharpImageResizer.Resize(buffer);
        var url = await storage.UploadFileAsync("social/event/assets", fileName, "images/webp", file.FileContents);
        var result = new UploadEventImageResponse { Url = url.ToAbsoluteUrl() };
        var response = new Response<UploadEventImageResponse>(result);
        return response;
    }
}