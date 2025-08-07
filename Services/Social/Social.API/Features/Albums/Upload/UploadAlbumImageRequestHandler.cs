using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Resolvers;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Albums;

namespace Social.API.Features.Albums.Upload;

public class UploadAlbumImageRequestHandler(IAlbumRepository albumRepository, IAlbumImageRepository albumImageRepository, IStorage storage) : IRequestHandler<UploadAlbumImageRequest, Response<UploadAlbumImageResponse>>
{
    public async Task<Response<UploadAlbumImageResponse>> Handle(UploadAlbumImageRequest request, CancellationToken cancellationToken)
    {
        
        var albumsSpecification = new GetAlbumByAccountIdSpecification(request.AccountId, request.AlbumId, "Images");
        var album = albumRepository.Get(albumsSpecification);

        if (album == null)
        {
            throw new AlbumNotFoundException(ErrorMessages.AlbumNotFound);
        }

        if (album.AccountId != request.AccountId)
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }
        
        var fileName = $"{Guid.NewGuid()}.webp";
        var buffer = await request.File.FileGetByte();
        var file = SkiaSharpImageResizer.Resize(buffer);
        var url = await storage.UploadFileAsync("social/albums/images", fileName, "images/webp", file.FileContents);
        var albumImage = new AlbumImage(request.AlbumId, url);
        albumImageRepository.Add(albumImage);
        
        await albumImageRepository.SaveAsync(cancellationToken);
        
        var result = new UploadAlbumImageResponse(url.ToAbsoluteUrl());
        var response = new Response<UploadAlbumImageResponse>(result);
        return response;
    }
}