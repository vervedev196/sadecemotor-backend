using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Resolvers;

namespace Social.API.Features.Communities.UploadImage;

public class UploadCommunityImageRequestRequestHandler(IStorage storage) : IRequestHandler<UploadCommunityImageRequest, Response<UploadCommunityImageResponse>>
{
    public async Task<Response<UploadCommunityImageResponse>> Handle(UploadCommunityImageRequest request, CancellationToken cancellationToken)
    {
        var fileName = $"{Guid.NewGuid()}.webp";
        var buffer = await request.File.FileGetByte();
        var file = SkiaSharpImageResizer.Resize(buffer);
        var url = await storage.UploadFileAsync("social/community/assets", fileName, "images/webp", file.FileContents);
        var result = new UploadCommunityImageResponse { Url = url.ToAbsoluteUrl() };
        var response = new Response<UploadCommunityImageResponse>(result);
        return response;
    }
}