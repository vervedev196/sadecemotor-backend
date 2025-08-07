using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Resolvers;

namespace Social.API.Features.Posts.Upload;

public class UploadImageRequestHandler(IStorage storage) : IRequestHandler<UploadImageRequest, Response<UploadImageResponse>>
{
    public async Task<Response<UploadImageResponse>> Handle(UploadImageRequest request, CancellationToken cancellationToken)
    {
        string url;
        if (request.File.FileIsImage())
        {
            var fileName = $"{Guid.NewGuid()}.webp";
            var buffer = await request.File.FileGetByte();
            var file = SkiaSharpImageResizer.Resize(buffer);
            url = await storage.UploadFileAsync("social/posts/assets", fileName, "images/webp", file.FileContents);
        }
        else
        {
            url = await storage.UploadFileAsync("social/posts/assets", request.File);
        }
       
       
        var result = new UploadImageResponse(url.ToAbsoluteUrl());
        var response = new Response<UploadImageResponse>(result);
        return response;
    }
}