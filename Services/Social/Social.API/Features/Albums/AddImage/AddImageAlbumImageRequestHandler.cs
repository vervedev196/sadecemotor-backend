using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Resolvers;

namespace Social.API.Features.Albums.AddImage;

public class AddAlbumImageRequestHandler(IStorage storage) : IRequestHandler<AddAlbumImageRequest, Response<AddAlbumImageResponse>>
{
    public async Task<Response<AddAlbumImageResponse>> Handle(AddAlbumImageRequest request, CancellationToken cancellationToken)
    {
        var fileName = $"{Guid.NewGuid()}.webp";
        var buffer = await request.File.FileGetByte();
        var file = SkiaSharpImageResizer.Resize(buffer);
        var url = await storage.UploadFileAsync("social/albums/images", fileName, "images/webp", file.FileContents);
        var result = new AddAlbumImageResponse(url.ToAbsoluteUrl());
        var response = new Response<AddAlbumImageResponse>(result);
        return response;
    }
}